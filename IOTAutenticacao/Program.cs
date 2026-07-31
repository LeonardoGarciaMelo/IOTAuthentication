using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using IOTAutenticacao.Data;
using IOTAutenticacao.Services;

//Carrega as variáveis de ambiente do arquivo .env
Env.Load();

var builder = WebApplication.CreateBuilder(args);

//Captura as variáveis de ambiente necessárias para a conexão com o banco Oracle
var user = Environment.GetEnvironmentVariable("ORACLE_USER");
var pass = Environment.GetEnvironmentVariable("ORACLE_PASSWORD");
var host = Environment.GetEnvironmentVariable("ORACLE_HOST");
var port = Environment.GetEnvironmentVariable("ORACLE_PORT");
var sid = Environment.GetEnvironmentVariable("ORACLE_SID");

// String de conexão Oracle
var connectionString = $"User Id={Environment.GetEnvironmentVariable("ORACLE_USER")};" +
                                $"Password={Environment.GetEnvironmentVariable("ORACLE_PASSWORD")};" +
                                $"Data Source={Environment.GetEnvironmentVariable("ORACLE_HOST")}:" +
                                $"{Environment.GetEnvironmentVariable("ORACLE_PORT")}/{Environment.GetEnvironmentVariable("ORACLE_SID")}";

// Injeta o contexto do banco de dados usando a string de conexão Oracle
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(connectionString));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<CartaoService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
