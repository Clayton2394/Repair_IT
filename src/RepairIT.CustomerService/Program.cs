using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using RepairIT.CustomerService.Data;
using RepairIT.CustomerService.Repositories;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Configuration;

const string PolitiqueCorsClient = "ClientBlazor";

var builder = WebApplication.CreateBuilder(args);

// Configuration typée (pattern Options)
builder.Services.Configure<BaseDeDonneesOptions>(builder.Configuration.GetSection(BaseDeDonneesOptions.Section));

// Persistance : PostgreSQL (une base dédiée à ce service, voir docker-compose.yml)
builder.Services.AddDbContext<ClientsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Clients")));

// Injection des dépendances
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ClientsDbInitializer>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "RepairIT - Clients",
    Version = "v1",
    Description = "Gestion des clients : ajout, modification et export CSV."
}));
builder.Services.AddCors(options => options.AddPolicy(PolitiqueCorsClient, policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:OriginesAutorisees").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<ClientsDbInitializer>().InitialiserAsync();
}

if (app.Environment.IsDevelopment())
{
    // Interface Swagger : http://localhost:<port>/swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(PolitiqueCorsClient);
app.MapControllers();

app.Run();
