using Microsoft.AspNetCore.Components;
using TodoTask.Models;
using TodoTask.Services;

namespace TodoTask.Components.Pages
{
    public partial class TodoTaskDetailsComponent
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        private TodoTaskService todoService { get; set; }

        [Inject]
        private NavigationManager navigationManager { get; set; }

        private TodoTaskModel? taskDetails = new();

        protected override async Task OnInitializedAsync()
        {
            taskDetails = await todoService.GetTodoById(Id);

            if(taskDetails == null)
            {
                navigationManager.NavigateTo("/todolist");
            }
        }


        private void NavigateToUpdate(int id)
        {
            navigationManager.NavigateTo($"/todoupdate/{id}");
        }

        private async Task UpdateTaskStatus(int id)
        {
            await todoService?.UpdateStatusTask(id);
        }
    }
}
