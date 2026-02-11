using Microsoft.AspNetCore.Components;
using TodoTask.Models;
using TodoTask.Services;

namespace TodoTask.Components.Pages.AuthPages
{
    public partial class RegisterComponent
    {
        [Inject]
        private AuthService _authService { get; set; }

        [Inject]
        private NavigationManager _navigationManager { get; set; }


        private Registerform registerForm { get; set; } = new Registerform();

        private async Task Register()
        {
            bool response = await _authService.RegisterAsync(registerForm);

            if (response)
            {
                _navigationManager.NavigateTo("/todolist");
            }
        }
    }
}
