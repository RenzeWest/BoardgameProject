using BoardgameProject.DomainServices;
using BoardgameProject.Infrastructure;
using BoardgameProject.Infrastructure.Data;
using BoardgameProject.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IGameNightRepository, GameNightRepository>();

// Get the secret connection string
var connection = string.Empty;

if (builder.Environment.IsDevelopment())
{
    connection = builder.Configuration.GetValue<string>("ConnectionStringAzureSQL");
} else
{
    connection = Environment.GetEnvironmentVariable("AZURE_SQL_CONNECTIONSTRING");
}

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(connection, sqlOptions =>
    {
        sqlOptions.MigrationsHistoryTable("EFMigrationHistory", DatabaseContext.SQL_SCHEMA);
    }));

builder.Services.AddDbContext<IdentityDatabaseContext>(
    options =>
    {
        options.UseSqlServer(connection, sqlOptions =>
        {
            sqlOptions.MigrationsHistoryTable("EFMigrationHistory", IdentityDatabaseContext.SQL_SCHEMA);
        });
    });

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedPhoneNumber = false;

    // Password settings, for now I won't add to much security, it only needs to be 5 characters long
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 5;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<IdentityDatabaseContext>()
.AddDefaultTokenProviders();

// Auth Middleware
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
        name: "gamenightdetails",
        pattern: "gamenight/gamenightdetails/{id:int}",
        defaults: new { controller = "GameNight", action = "GameNightDetails"});


app.Run();
