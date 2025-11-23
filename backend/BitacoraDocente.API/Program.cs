using BitacoraDocente.Dominio;
using BitacoraDocente.Dominio.Servicios;
using BitacoraDocente.Dominio.Servicios.Implementacion;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

var corsPolicyName = "FrontendPolicy";

var cadenaConexion = builder.Configuration.GetConnectionString("ConnectionStringMariaDB");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(cadenaConexion, ServerVersion.AutoDetect(cadenaConexion)));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 👇 Aquí agregamos CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicyName, policy =>
    {
        policy
            .WithOrigins("http://localhost:5173") // tu frontend Vite
            .AllowAnyHeader()
            .AllowAnyMethod();
        // .AllowCredentials(); // solo si usas cookies / auth con credenciales
    });
});

builder.Services.AddScoped<IEstudianteServicio, EstudianteServicio>();
builder.Services.AddScoped<IAreaCurricularServicio, AreaCurricularServicio>();
builder.Services.AddScoped<IPlanificacionServicio, PlanificacionServicio>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(corsPolicyName);

app.UseAuthorization();

app.MapControllers();

app.Run();
