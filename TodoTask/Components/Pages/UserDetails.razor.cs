using Microsoft.AspNetCore.Components;
using TodoTask.Models;
using TodoTask.Services;

namespace TodoTask.Components.Pages
{
    public partial class UserDetails
    {
        [Inject]

        private UserService _userService { get; set; }

        [Inject]
        private JwtTokenService _jwtTokenService { get; set; }

        [Inject]
        private NavigationManager _navigationManager { get; set; }

        private int id { get; set; }

        private UserModel user { get; set; } = new UserModel();
        protected override async Task OnInitializedAsync()
        {
            int? id = await _jwtTokenService.GetUserIdFromtoken();

            if(id == null)
            {
              _navigationManager.NavigateTo("/login");
                return;
            }

            user = await _userService.GetUserByIdAsync(id.Value);
        }
    }
}
