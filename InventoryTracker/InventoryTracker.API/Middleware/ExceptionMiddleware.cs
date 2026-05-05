
using System.Text.Json;
using InventoryTracker.Application.Exceptions;

namespace InventoryTracker.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BusinessException ex)
            {
                await HandleException(context, ex.Message, ex.StatusCode);
            }
            
            catch (Exception ex)
            {
                await HandleException(context, "Something went wrong", 500);
            }
            
        }

        private static Task HandleException(HttpContext context, string message, int statusCode)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var response = new
            {
                message = message
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}