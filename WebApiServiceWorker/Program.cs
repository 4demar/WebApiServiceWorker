
using Infra.IoC;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using WorkerService;

var builder = WebApplication.CreateBuilder(args);

// linha abaixo concatena o conteudo desse arquivo no arquivo de configuração appSettings.json

builder.Services.AddHttpClient();
builder.Services.RegistrarServico();
builder.Services.AddHostedService(provider => provider.GetRequiredService<Worker>());

builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddHealthChecks();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Projeto Base Api com ServiceWorker", Version = "v1" });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();
app.UseCors(x => x.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.UseCors();
app.UseHttpsRedirection();
app.Run();

public partial class Program { }