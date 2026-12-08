using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Services;
using GerenciadorMetasFinanceiras.Infra.Repositories;
using GerenciadorMetasFinanceiras.Infra.Data;
using Microsoft.EntityFrameworkCore;
using GerenciadorMetasFinanceiras.Core.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IMetaFinanceiraRepository, MetaFinanceiraRepository>();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<ITransacaoRepository, TransacaoRepository>();

builder.Services.AddScoped<MetaFinanceiraService>();

builder.Services.AddScoped<TransacaoService>();

builder.Services.AddScoped<UsuarioService>();

builder.Services.AddDbContext<GerenciadorMetasFinanceirasContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("ConexaoSQLite")));

builder.Logging.AddSimpleConsole(opcoes =>
{
    opcoes.TimestampFormat = "dd/MM/yyyy HH:mm:ss ";
});

builder.Services.AddCors(opcoes =>
{
    opcoes.AddPolicy("FrontHtml", politica =>
    {
        politica.WithOrigins("https://localhost:7241")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("FrontHtml");

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();