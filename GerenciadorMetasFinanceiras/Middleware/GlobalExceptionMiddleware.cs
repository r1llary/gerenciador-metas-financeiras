using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GerenciadorMetasFinanceiras.Core.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate proximo;
        private readonly ILogger<GlobalExceptionMiddleware> logger;

        public GlobalExceptionMiddleware(
            RequestDelegate proximo,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            this.proximo = proximo;
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext contexto)
        {
            try
            {
                await proximo(contexto);
            }
            catch (Exception ex)
            {
                if (contexto.Response.HasStarted)
                {
                    logger.LogError(ex,
                        "Não foi possível tratar a exceção porque a resposta já foi iniciada.");

                    throw;
                }

                contexto.Response.Clear();
                contexto.Response.ContentType = "application/json";

                contexto.Response.StatusCode = ex switch
                {
                    KeyNotFoundException => StatusCodes.Status404NotFound,
                    ArgumentException => StatusCodes.Status400BadRequest,
                    InvalidOperationException => StatusCodes.Status409Conflict,
                    _ => StatusCodes.Status500InternalServerError
                };

                string mensagem = ex switch
                {
                    KeyNotFoundException => ex.Message,
                    ArgumentException => ex.Message,
                    InvalidOperationException => ex.Message,
                    _ => "Ocorreu um erro interno na aplicação."
                };

                if (contexto.Response.StatusCode == StatusCodes.Status500InternalServerError)
                {
                    logger.LogError(ex,
                        "Ocorreu um erro inesperado na aplicação.");
                }
                else
                {
                    logger.LogWarning(ex,
                        "A requisição foi rejeitada.");
                }

                await contexto.Response.WriteAsJsonAsync(new
                {
                    message = mensagem
                });
            }
        }
    }
}