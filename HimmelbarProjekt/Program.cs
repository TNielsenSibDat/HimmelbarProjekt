using HimmelbarProjekt.Components;
using HimmelbarProjekt.DB;
using HimmelbarProjekt.Repositories;
using HimmelbarProjekt.Services;

namespace HimmelbarProjekt
{
    public class Program
    {
        public static void Main(string[] args)
        {

            string connectionstring = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "DB", "HimmelBarDb.db");
            connectionstring = System.IO.Path.GetFullPath(connectionstring);

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddScoped<ItemService>();
            builder.Services.AddScoped<ItemRepository>();
            builder.Services.AddScoped<OrderRepository>();
            builder.Services.AddScoped<OrderService>();
            builder.Services.AddScoped<IngredientRepository>();
            builder.Services.AddScoped<IngredientService>();
            builder.Services.AddSingleton<CartService>();
            
            builder.Services.AddSingleton<IDatabaseFactory>(_ => new SQLiteDatabaseFactory(connectionstring));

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
