using BoardgameProject.DomainServices;
using BoardgameProject.Infrastructure;
using BoardgameProject.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);




// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<IGameNightRepository, GameNightRepository>();

// Get the secret connection string
var connection = string.Empty;

if (builder.Environment.IsDevelopment())
{
    connection = builder.Configuration.GetValue<string>("ConnectionStringAzureSQL");
}
else
{
    connection = Environment.GetEnvironmentVariable("AZURE_SQL_CONNECTIONSTRING");
}

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(connection, sqlOptions =>
    {
        sqlOptions.MigrationsHistoryTable("EFMigrationHistory", DatabaseContext.SQL_SCHEMA);
    }));



// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
