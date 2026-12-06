using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using RepairIT.Shared.Configuration;
using RepairIT.UserService.Data;
using RepairIT.UserService.Repositories;
using RepairIT.UserService.Services;

const string PolitiqueCorsClient = "ClientBlazor";

var builder = WebApplication.CreateBuilder(args);

// Configuration typée (pattern Options)
builder.Services.Configure<BaseDeDonneesOptions>(builder.Configuration.GetSection(BaseDeDonneesOptions.Section));

// Persistance : PostgreSQL (une base dédiée à ce service, voir docker-compose.yml)
builder.Services.AddDbContext<UtilisateursDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Utilisateurs")));

// Injection des dépendances
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
builder.Services.AddScoped<IUtilisateurService, UtilisateurService>();
builder.Services.AddScoped<UtilisateursDbInitializer>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "RepairIT - Utilisateurs",
    Version = "v1",
    Description = "Gestion des utilisateurs : création, attribution de rôle, activation/désactivation et export CSV."
}));
builder.Services.AddCors(options => options.AddPolicy(PolitiqueCorsClient, policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:OriginesAutorisees").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<UtilisateursDbInitializer>().InitialiserAsync();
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
