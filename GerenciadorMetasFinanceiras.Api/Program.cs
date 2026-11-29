using GerenciadorMetasFinanceiras.Core.Interfaces;
using GerenciadorMetasFinanceiras.Core.Services;
using GerenciadorMetasFinanceiras.Infra.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IMetaFinanceiraRepository, MetaFinanceiraRepository>();

builder.Services.AddSingleton<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddSingleton<ITransacaoRepository, TransacaoRepository>();

builder.Services.AddScoped<MetaFinanceiraService>();

builder.Services.AddScoped<TransacaoService>();

builder.Services.AddScoped<UsuarioService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();