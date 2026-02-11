using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using TodoTask.Data;
using TodoTask.Models;

namespace TodoTask.Services
{
    public class AuthService
    {
        private readonly LocalStorageService _localStorageService;
        private readonly JwtTokenService _jwtTokenService;
        private readonly TodoTaskContext _context;

        public event Action? OnAuthStateChanged;


        public AuthService(LocalStorageService localStorageService , JwtTokenService jwtTokenService, TodoTaskContext context)
        {
            _localStorageService = localStorageService;
            _jwtTokenService = jwtTokenService;
            _context = context;
        }


        #region Register
        public async Task<bool> RegisterAsync(Registerform registerForm)
        {
            if( await _context.Users.AnyAsync(u => u.Email == registerForm.Email))
            {
                return false;
            }

            if (await _context.Users.AnyAsync(u => u.Username == registerForm.Username))
            {
                return false;
            }

            var user = new UserModel
            {
                Username = registerForm.Username,
                Email = registerForm.Email,
                PasswordHash = HashPassword(registerForm.Password)
            };

            // l'utilisateur est creer 
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Gestion du token
            string token = _jwtTokenService.GenerateToken(user);
            await _localStorageService.SetItemAsync("authToken",token);
            NotityStateChanged();
            return true;
        }
        #endregion

        #region Login
        public async Task<bool> LoginAsync(LoginForm loginForm)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginForm.Email);

            if (user == null)
            {
                return false;
            }

            if(!VerifyPassword(loginForm.Password , user.PasswordHash))
            {
                return false;
            }

            string token = _jwtTokenService.GenerateToken(user);
            await _localStorageService.SetItemAsync("authToken",token);
            NotityStateChanged();
            return true;
        }
        #endregion

        #region Logout
        public async Task LogoutAsync()
        {
            await _localStorageService.ClearAsync();
            // dans le cas ou on ne veut pas tout supprimer du local storage : RemoveItem
            //await _localStorageService.RemoveItemAsync("authToken");
            NotityStateChanged();
        }
        #endregion

        #region HashPassword
        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
        #endregion

        #region VerifyPassword
        private static bool VerifyPassword(string password , string hash)
        {
            return HashPassword(password) == hash;
        }
        #endregion

        #region Notify Change
        private void NotityStateChanged()
        {
            OnAuthStateChanged?.Invoke();
        }
        #endregion
    }
}
