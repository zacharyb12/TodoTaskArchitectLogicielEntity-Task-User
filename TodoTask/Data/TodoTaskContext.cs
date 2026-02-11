using Microsoft.EntityFrameworkCore;
using TodoTask.Models;

namespace TodoTask.Data
{
    /*
     * Microsoft.EntityFrameworkCore
     * Microsoft.EntityFrameworkCore.Design
     * Microsoft.EntityFrameworkCore.SqlServer
     * Microsoft.EntityFrameworkCore.Tools
     */
    public class TodoTaskContext : DbContext
    {

        public TodoTaskContext(DbContextOptions<TodoTaskContext> options) : base(options) { }

        public DbSet<TodoTaskModel> TodoTasks { get; set; }

        public DbSet<UserModel> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(typeof(TodoTaskContext).Assembly);
        }
    }
}
