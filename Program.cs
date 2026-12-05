///////////////////////////////////////////////////////////////////////////////////////////////////
/// Tutorial: Get started with Razor Pages in ASP.NET Core
/// https://learn.microsoft.com/en-us/aspnet/core/tutorials/razor-pages/razor-pages-start?view=aspnetcore-8.0&tabs=visual-studio
/// Note instances of "RazorPagesMovieContext" replaced with "_01_07_2025_tutorial_razor_pagesContext"
///////////////////////////////////////////////////////////////////////////////////////////////////

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using RazorPagesMovie.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

var secKey = builder.Configuration["Stripe:secKey"];
StripeConfiguration.ApiKey = secKey;
// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddControllersWithViews()
    .AddRazorOptions(options =>
    {
        options.ViewLocationFormats.Add("Shared/Components/Notifications/Default.cshtml");
    });

builder.Services.AddDbContext<_01_07_2025_tutorial_razor_pagesContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();

// Trying to remove UserID from from URL
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    SeedData.Initialize(services);
}

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

app.UseHttpsRedirection(); // Redirect HTTP requests to HTTPS
//app.UseStaticFiles(); // Serve static files (e.g., CSS, JavaScript, images)
app.UseRouting(); // Adds route matching to the middleware
                  // 
app.UseSession(); // Trying to remove UserID from from URL

app.UseAuthorization(); // Authorizes a user to access secure resources (not used in this example app, could be removed)

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run(); // Run the application
