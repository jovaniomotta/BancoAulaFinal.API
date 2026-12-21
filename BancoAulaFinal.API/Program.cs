using System.Text.Json.Serialization;
using BancoAulaFinal.API.Data;
using BancoAulaFinal.API.Middlewares;
using BancoAulaFinal.API.Repositories;
using BancoAulaFinal.API.Repositories.Interfaces;
using BancoAulaFinal.API.Services;
using BancoAulaFinal.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<BancoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Padrao")));

// Repositories
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<IAgenciaRepository, AgenciaRepository>();
builder.Services.AddScoped<ITransacaoRepository, TransacaoRepository>();

//  Services
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IContaService, ContaService>();
builder.Services.AddScoped<IAgenciaService, AgenciaService>();
builder.Services.AddScoped<IOperacaoBancariaService, OperacaoBancariaService>();

// Controllers + Enums 
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Middleware Global de Tratamento de Exceções
app.UseMiddleware<ExceptionMiddleware>();

// Pipeline HTTP + Swagger UI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "BancoAulaFinal API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
