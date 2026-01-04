using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace Portfolio.API.Infrastructure.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = exception switch
            {
                InvalidOperationException => new ErrorResponse(
                    HttpStatusCode.BadRequest,
                    exception.Message),

                DbUpdateException dbEx
                    when dbEx.InnerException is SqlException sqlEx
                        && (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                   => new ErrorResponse(
                        HttpStatusCode.Conflict,
                        "Duplicate record."),

                _ => new ErrorResponse(
                    HttpStatusCode.InternalServerError,
                    "An unexpected error occurred.")
            };

            context.Response.StatusCode = (int)response.StatusCode;
            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
    public record ErrorResponse(HttpStatusCode StatusCode, string Message);

}
