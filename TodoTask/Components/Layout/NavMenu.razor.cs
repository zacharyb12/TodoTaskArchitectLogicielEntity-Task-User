using Microsoft.AspNetCore.Components;
using TodoTask.Services;

namespace TodoTask.Components.Layout
{
    public partial class NavMenu : IDisposable
    {

        [Inject]
        private AuthService _authService { get; set; }

        [Inject]
        private JwtTokenService jwtTokenService { get; set; }


        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if(firstRender)
            {
                // abonnement à l'evenement de changement d'état de l'authService
                _authService.OnAuthStateChanged += AuthStateChange;
                // initialisation lors du Rendu
                await RefreshUserStatus();
            }
        }


        // methode appelé lorsque l'état d'authentification change
        private async void AuthStateChange()
        {
            await RefreshUserStatus();
        }


        // rafraichir l'atat de l'utilisateur
        private async Task RefreshUserStatus()
        {
            await InvokeAsync(StateHasChanged);
        }


        public void Dispose()
        {
            _authService.OnAuthStateChanged -= AuthStateChange;
        }
    }
}
