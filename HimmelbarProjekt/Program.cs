using HimmelbarProjekt.Components;
using HimmelbarProjekt.DB;
using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Repositories;
using HimmelbarProjekt.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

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
            builder.Services.AddScoped<IItemRepository, ItemRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<OrderService>();
            builder.Services.AddScoped<IIngredientRepository, IngredientRepository>();
            builder.Services.AddScoped<IngredientService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<UserService>();
            builder.Services.AddSingleton<CartService>();
            builder.Services.AddSingleton<OrderNotification>();
            builder.Services.AddScoped<AgeVerifyService>();
            builder.Services.AddSingleton<IDatabaseFactory>(_ => new SQLiteDatabaseFactory(connectionstring));


            //Authentication og Authorization
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => { options.LoginPath = "/login"; options.AccessDeniedPath = "/access-denied"; });
            builder.Services.AddAuthorization();
            builder.Services.AddCascadingAuthenticationState();


            var app = builder.Build();


            AddLogoutEndpoint(app);


            app.MapPost("/account/login", async (HttpContext context, IUserRepository userRepository) =>
            {
                //finder form fra httpcontexts http request
                var form = await context.Request.ReadFormAsync();

                //henter data fra form
                var username = form["username"].ToString();
                var password = form["password"].ToString();

                //finder useren hvis username og password er lig variablerne username og password
                var user = userRepository.ReadAllUsers().FirstOrDefault(x => x.username == username && x.password == password);

                //Hvis user er null sendes parameteren error=true med i URL så vi kan bruge den til fejlhåndering på UI siden
                if (user == null)
                {
                    return Results.Redirect("/login?error=true");
                }

                //Opretter liste af claims (oplysninger om en User)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.username),
                    new Claim(ClaimTypes.Role, user.role),
                    new Claim(ClaimTypes.NameIdentifier, user.userId.ToString())
                };


                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                //Sender useren til forsiden
                return Results.Redirect("/");
            });






            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

           app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }


        private static void AddLogoutEndpoint(WebApplication app)
        {
            app.MapPost("/account/logout", async (HttpContext context) =>
            {

                await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                //Sender useren til forsiden
                return Results.Redirect("/");

            });
        }
    }
}
