using Blazored.LocalStorage;
using Microsoft.EntityFrameworkCore;
using TodoTask.Components;
using TodoTask.Data;
using TodoTask.Services;

namespace TodoTask
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("MyConnection");

            builder.Services.AddDbContext<TodoTaskContext>(
                options => options.UseSqlServer(connectionString)
                );

            // ajout de blazored Localstorage
            builder.Services.AddBlazoredLocalStorage();

            // Ajout des services de l'application
            builder.Services.AddScoped<TodoTaskService>();
            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<JwtTokenService>();
            builder.Services.AddScoped<LocalStorageService>();
            builder.Services.AddScoped<AuthService>();

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
