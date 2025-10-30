using System.Net;
using System.Text.Json;

namespace GestorAlumnosApi.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                // si todo va bien, sigue el request normalmente
                await _next(context);
            }
            catch (Exception ex)
            {
                // log interno para devs
                _logger.LogError(ex, "Unhandled exception");

                // respuesta uniforme para el cliente
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var errorPayload = new
                {
                    status = context.Response.StatusCode,
                    error = "Error inesperado del servidor"
                };

                var json = JsonSerializer.Serialize(errorPayload);
                await context.Response.WriteAsync(json);
            }
        }
    }
}
