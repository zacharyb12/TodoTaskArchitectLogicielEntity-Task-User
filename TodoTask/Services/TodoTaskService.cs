using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using TodoTask.Data;
using TodoTask.Models;

namespace TodoTask.Services
{
    public class TodoTaskService
    {
        private readonly TodoTaskContext _context;
        private readonly JwtTokenService _jwtTokenService;
        private readonly NavigationManager _navigationManager;
        public TodoTaskService(TodoTaskContext todoTaskContext , JwtTokenService jwtTokenService , NavigationManager navigationManager)
        {
            _context = todoTaskContext; 
            _jwtTokenService = jwtTokenService;
            _navigationManager = navigationManager;
        }

        #region Get All Tasks
        public async Task<List<TodoTaskModel>> GetAllTasks()
        {
            int? id = await _jwtTokenService.GetUserIdFromtoken();
            
            if(id == null)
            {
                _navigationManager.NavigateTo("/");
                return new List<TodoTaskModel>();
            }

            int userId = id.Value;
            return await _context.TodoTasks.Where(t => t.UserId == userId).ToListAsync();
        }
        #endregion

        #region Get By Id
        public async Task<TodoTaskModel?> GetTodoById(int id)
        {
            return await _context.TodoTasks.FindAsync(id);
        }
        #endregion

        #region Add Task
        public async Task AddTask(TodoTaskModel newTask)
        {
            _context.TodoTasks.Add(newTask);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Remove Task
        public async Task RemoveTask(TodoTaskModel taskToDelete)
        {
            _context.TodoTasks.Remove(taskToDelete);
            await _context.SaveChangesAsync();

        }
        #endregion

        #region Update Task
        public async Task UpdateTask(TodoTaskModel taskToUpdate)
        {
            _context.TodoTasks.Update(taskToUpdate);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Update Status Task
        public async Task UpdateStatusTask(int id)
        {
            TodoTaskModel? taskToUpdate = await GetTodoById(id);

            if(taskToUpdate != null)
            {
                taskToUpdate.IsCompleted = !taskToUpdate.IsCompleted;
                _context.TodoTasks.Update(taskToUpdate);
                await _context.SaveChangesAsync();
            }
        }
        #endregion
    }
}
