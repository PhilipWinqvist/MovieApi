using Microsoft.AspNetCore.Mvc;
using MovieCore.Exceptions;

namespace MovieApi.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            catch (ApiException ex)
            {
                await WriteProblemAsync(context, ex.StatusCode, ex.Title, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ohanterat fel");
                await WriteProblemAsync(context, StatusCodes.Status500InternalServerError,
                    "Internal Server Error", "Ett oväntat fel inträffade.");
            }
        }

        private static async Task WriteProblemAsync(HttpContext context, int status, string title, string detail)
        {
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
        }
    }
}