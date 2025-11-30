using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Config do ocelot.json
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// Registrar Ocelot
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

// Executar Ocelot
await app.UseOcelot();

app.Run();
