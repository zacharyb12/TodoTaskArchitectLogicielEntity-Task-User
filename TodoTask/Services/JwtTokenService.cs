using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoTask.Models;

namespace TodoTask.Services
{
    public class JwtTokenService
    {
        /*
         * System.IdentityModel.Tokens.Jwt
         */

        private readonly IConfiguration _configuration;

        private readonly LocalStorageService _localStorageService;

        private readonly NavigationManager _navigationManager;

        public JwtTokenService(
                                IConfiguration configuration,
                                LocalStorageService localStorageService,
                                NavigationManager navigationManager
                                )
        {
            _configuration = configuration;
            _localStorageService = localStorageService;
            _navigationManager = navigationManager;
        }


        #region Generatetoken
        public string GenerateToken(UserModel user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub , user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email , user.Email),
                new Claim("username" , user.Username),
                new Claim(JwtRegisteredClaimNames.Jti , Guid.NewGuid().ToString()),
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience : jwtSettings["Audience"],
                claims : claims,
                //expires : DateTime.UtcNow.AddHours(1),
                expires : DateTime.UtcNow.AddHours(double.Parse(jwtSettings["ExpireInHours"]!)),
                signingCredentials : credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
        #endregion

        #region ValidateToken
        public ClaimsPrincipal? ValidateToken(string token)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var tokenHandler = new JwtSecurityTokenHandler();
            tokenHandler.InboundClaimTypeMap.Clear();

            try
            {
                var principal = tokenHandler.ValidateToken(token , 
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings["Issuer"],
                        ValidAudience = jwtSettings["Audience"],
                        IssuerSigningKey = key
                    }, out _
                  );
                return principal;
            }
            catch
            {
                return null;
            }
        }
        #endregion

        #region GetIdFromToken
        public async Task<int?> GetUserIdFromtoken()
        {
            try
            {
                string? token = await _localStorageService.GetItemAsync("authToken");

                if(token == null)
                {
                    _navigationManager.NavigateTo("/");
                    return null;
                }

                var principal = ValidateToken(token);

                if (principal == null)
                {
                    _navigationManager.NavigateTo("/");
                    return null;
                }

                var userId = principal.FindFirst("sub")?.Value;
                if (userId == null)
                {
                    _navigationManager.NavigateTo("/");
                    return null;
                }

                return int.Parse(userId);
            }
            catch
            {
                _navigationManager.NavigateTo("/");
                return null;
            }
        }
        #endregion
    }
}
