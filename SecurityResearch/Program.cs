using SecurityResearch.Repositories.Interfaces;
using SecurityResearch.Repositories;
using SecurityResearch.Services.Interfaces;
using SecurityResearch.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession();

bool useVulnerable = builder.Configuration.GetValue<bool>("UseVulnerableImplementation");
var connectionString = builder.Configuration.GetConnectionString("Default")!;

if (useVulnerable)
{
    builder.Services.AddScoped<IUserRepository>(_ => new VulnerableUserRepository(connectionString));
    builder.Services.AddScoped<IAuthService, VulnerableAuthService>();
}
else
{
    builder.Services.AddScoped<IUserRepository>(_ => new SecureUserRepository(connectionString));
    builder.Services.AddScoped<IAuthService, SecureAuthService>();
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();