using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShopBlazor.Components;
using OnlineShopBlazor.Models.Db;
using OnlineShopBlazor.Models.Services;
using OnlineShopBlazor.Models.Validations;
using System.Configuration;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("OnlineShopContext") ?? throw new InvalidOperationException("Connection string 'OnlineShopContext' not found.");

builder.Services.AddDbContextFactory<OnlineShopContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddQuickGridEntityFrameworkAdapter();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddBlazorBootstrap();
builder.Services.AddValidatorsFromAssemblyContaining<UserValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<RecoveryValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<ResetPasswordValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<OrderValidator>();

//------------------------------------------------------------

// --- Authentication Configuration START ---
builder.Services.AddAuthentication("MyCookieAuth") // Use a specific scheme name
    .AddCookie("MyCookieAuth", options => // Must match scheme name above
    {
        options.Cookie.Name = "OnlineShop.Auth";
        options.LoginPath = "/login"; // Page users are sent to when they need to log in
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Cookie expiration
    });

builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<LoginService>();
builder.Services.AddRazorPages();

//------------------------------------------------------------

//builder.Services.AddDbContextFactory<OnlineShopBlazor.Models.Db.OnlineShopContext>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseMigrationsEndPoint();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();



app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

//---------------------run razor pages------------------------
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.UseAntiforgery();
//------------------------------------------------------------

app.Run();
