using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using InventoryService.Data;

var builder = WebApplication.CreateBuilder(args);

// Controllers (necessário para ControllerBase)
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext (SQL Server ou SQLite, escolha abaixo)
builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Se estiver usando SQLite, troque por:
// options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));

var app = builder.Build();

// Swagger durante desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
