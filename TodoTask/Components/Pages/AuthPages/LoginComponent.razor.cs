using Microsoft.AspNetCore.Components;
using TodoTask.Models;
using TodoTask.Services;

namespace TodoTask.Components.Pages.AuthPages
{
    public partial class LoginComponent : IDisposable
    {
        [Inject]
        private AuthService _authService { get; set; }

        [Inject]
        private JwtTokenService _jwtTokenService { get; set; }

        [Inject]
        private NavigationManager _navigationManager { get; set; }

        private LoginForm loginForm { get; set; } = new LoginForm();

        private int? id { get; set; } = null;


        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {

                // ici on s'abonne à l'evenement de changement d'etat de l'authService
                _authService.OnAuthStateChanged += AuthStateChange;
                // Initialise le status de l'utilisateur
                await RefreshUserStatus();
            }
        }

        #region Gestion  Event 
        private async void AuthStateChange()
        {
            // methode qui est appelé lorsque l'état d'authentification change
            await RefreshUserStatus();
        }
        #endregion

        #region Refresh User State
        private async Task RefreshUserStatus()
        {
            // Rafraichir l'été de l'utilisateur
            id = await _jwtTokenService.GetUserIdFromtoken();
            await InvokeAsync(StateHasChanged);

        }
        #endregion

        #region Login
        private async Task Login()
        {
            var response = await _authService.LoginAsync(loginForm);

            if(response)
            {
                StateHasChanged();
                _navigationManager.NavigateTo("/todolist");
            }

        }
        #endregion

        #region Logout
        private void Logout()
        {
            _authService.LogoutAsync();
            id = null;
            loginForm.Email = "";
            loginForm.Password = "";
            StateHasChanged();
            _navigationManager.NavigateTo("/");
        }
        #endregion

        #region Navigate To Register
        private void NavigateToRegister()
        {
            _navigationManager.NavigateTo("/register");
        }
        #endregion

        #region Dispose
        public void Dispose()
        {
            // se désabonner de l'evenement pour éviter les fuites de mémoire
            _authService.OnAuthStateChanged -= AuthStateChange;
        }
        #endregion
    }
}
