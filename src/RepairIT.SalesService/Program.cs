using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using RepairIT.SalesService.Configuration;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Repositories;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Configuration;

const string PolitiqueCorsClient = "ClientBlazor";

var builder = WebApplication.CreateBuilder(args);

// Configuration typée (pattern Options)
builder.Services.Configure<VentesOptions>(builder.Configuration.GetSection(VentesOptions.Section));
builder.Services.Configure<BaseDeDonneesOptions>(builder.Configuration.GetSection(BaseDeDonneesOptions.Section));

// Persistance : PostgreSQL (une base dédiée à ce service, voir docker-compose.yml)
builder.Services.AddDbContext<VentesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Ventes")));

// Injection des dépendances
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IVenteRepository, VenteRepository>();
builder.Services.AddScoped<IVenteService, VenteService>();
builder.Services.AddScoped<IStatistiquesService, StatistiquesService>();
builder.Services.AddScoped<VentesDbInitializer>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "RepairIT - Ventes",
    Version = "v1",
    Description = "Gestion commerciale : enregistrement et historique des ventes, chiffre d'affaires, top des produits et statistiques."
}));
builder.Services.AddCors(options => options.AddPolicy(PolitiqueCorsClient, policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:OriginesAutorisees").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<VentesDbInitializer>().InitialiserAsync();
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
