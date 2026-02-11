using Microsoft.AspNetCore.Components;
using TodoTask.Models;
using TodoTask.Services;

namespace TodoTask.Components.Pages
{
    public partial class TodoTaskUpdateComponent
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        private TodoTaskService todoService { get; set; }

        [Inject]
        private NavigationManager navigationManager { get; set; }

        private TodoTaskModel? taskToUpdate = new TodoTaskModel();

        protected override async Task OnInitializedAsync()
        {
            taskToUpdate = await todoService.GetTodoById(Id);

            if(taskToUpdate == null)
            {
                navigationManager.NavigateTo("/todolist");
            }
        }

        private async Task UpdateTask()
        {
            await todoService.UpdateTask(taskToUpdate);
            navigationManager.NavigateTo("/todolist");
        }

        private async Task DeleteTask()
        {
            await todoService.RemoveTask(taskToUpdate);
            navigationManager.NavigateTo("/todolist");

        }
    }
}
