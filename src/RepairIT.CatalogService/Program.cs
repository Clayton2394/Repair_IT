using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using RepairIT.CatalogService.Configuration;
using RepairIT.Shared.Configuration;
using RepairIT.CatalogService.Data;
using RepairIT.CatalogService.Repositories;
using RepairIT.CatalogService.Services;

const string PolitiqueCorsClient = "ClientBlazor";

var builder = WebApplication.CreateBuilder(args);

// Configuration typée (pattern Options)
builder.Services.Configure<CatalogueOptions>(builder.Configuration.GetSection(CatalogueOptions.Section));
builder.Services.Configure<BaseDeDonneesOptions>(builder.Configuration.GetSection(BaseDeDonneesOptions.Section));

// Persistance : PostgreSQL (une base dédiée à ce service, voir docker-compose.yml)
builder.Services.AddDbContext<CatalogueDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Catalogue")));

// Injection des dépendances
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IOrdinateurRepository, OrdinateurRepository>();
builder.Services.AddScoped<IOrdinateurService, OrdinateurService>();
builder.Services.AddScoped<CatalogueDbInitializer>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "RepairIT - Catalogue",
    Version = "v1",
    Description = "Gestion du catalogue des ordinateurs : CRUD, recherche, état du stock et export CSV."
}));
builder.Services.AddCors(options => options.AddPolicy(PolitiqueCorsClient, policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:OriginesAutorisees").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<CatalogueDbInitializer>().InitialiserAsync();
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
