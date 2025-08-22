using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace TaskManagementDemo.Middleware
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

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DbUpdateException dbEx) // DB constraint issues
            {
                _logger.LogError(dbEx, "Database update exception");
                await HandleDbExceptionAsync(context, dbEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await WriteJsonAsync(context, HttpStatusCode.InternalServerError,
                    "An unexpected error occurred. Please try again later.", detail: ex.Message);
            }
        }

        private static async Task HandleDbExceptionAsync(HttpContext context, DbUpdateException dbEx)
        {
            // Default
            var status = HttpStatusCode.BadRequest;
            var message = "Database constraint violated.";

            if (dbEx.InnerException is SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2627:
                    case 2601:
                        status = HttpStatusCode.Conflict;
                        message = "Duplicate task for the same Title and DueDate.";
                        break;
                    case 547:
                        status = HttpStatusCode.BadRequest;
                        message = "One or more database constraints failed.";
                        break;
                }
            }

            await WriteJsonAsync(context, status, message, detail: dbEx.InnerException?.Message ?? dbEx.Message);
        }

        private static async Task WriteJsonAsync(HttpContext context, HttpStatusCode code, string message, string? detail = null)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;

            var payload = new
            {
                success = false,
                message,
                detail
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }
}
