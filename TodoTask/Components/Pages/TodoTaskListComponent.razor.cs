using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using TodoTask.Models;
using TodoTask.Services;

namespace TodoTask.Components.Pages
{
    public partial class TodoTaskListComponent
    {

        [Inject]
        private TodoTaskService _taskService { get; set; }

        [Inject]
        private NavigationManager _navigationManager { get; set; }

        [Inject]
        private JwtTokenService _jwtTokenService { get; set; }

        private List<TodoTaskModel> todoList = new List<TodoTaskModel>();

        protected override async Task OnInitializedAsync()
        {
            int? id = await _jwtTokenService.GetUserIdFromtoken();

            if(id == null)
            {
                _navigationManager.NavigateTo("/");
                return;
            }

            await LoadTasks();
        }

        private async Task LoadTasks()
        {
            todoList = await _taskService.GetAllTasks();
        }

        private void NavigateToDetails(int id)
        {
            _navigationManager.NavigateTo($"/todoDetails/{id}");
        }

    }
}
