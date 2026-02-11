using Microsoft.AspNetCore.Components;
using TodoTask.Models;
using TodoTask.Services;

namespace TodoTask.Components.Pages
{
    public partial class TodoTaskAddComponent
    {

        [Inject]
        private TodoTaskService _todoService { get; set; }

        [Inject]
        private NavigationManager _navigationManager { get; set; }

        [Inject]
        JwtTokenService _jwtTokenService { get; set; }

        private TodoTaskModel newTask = new TodoTaskModel();

        protected override async Task OnInitializedAsync()
        {
            int? id = await _jwtTokenService.GetUserIdFromtoken();

            if(id == null)
            {
                _navigationManager.NavigateTo("/");
                return;
            }
        }

        public async Task AddTask()
        {
            int? id = await _jwtTokenService.GetUserIdFromtoken();

            if(id == null )
            {
                _navigationManager.NavigateTo("/");
            }

            newTask.UserId = id.Value;

            await _todoService.AddTask(newTask);
            _navigationManager.NavigateTo("/todolist");
        }

    }
}
