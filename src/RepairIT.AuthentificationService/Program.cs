using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "RepairIT - Authentification",
    Version = "v1",
    Description = "Authentification (Keycloak en V5)."
}));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Interface Swagger : http://localhost:<port>/swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
