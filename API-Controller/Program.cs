using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<StoreContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    option =>
    {
        option.MigrationsAssembly(nameof(Program));
    });
});   

var app = builder.Build();

// Configure the HTTP request pipeline

app.MapControllers();

app.Run();
