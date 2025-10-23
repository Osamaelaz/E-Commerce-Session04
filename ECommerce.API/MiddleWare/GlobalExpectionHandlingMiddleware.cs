using Domain.Execptions;
using Shared.ErrorModels;

namespace ECommerce.API.MiddleWare
{
    public class GlobalExpectionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExpectionHandlingMiddleware> _logger;

        public GlobalExpectionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExpectionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
                if (context.Response.StatusCode == StatusCodes.Status404NotFound)
                    await HandleNotFoundApiAsync(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                await HandleGlobalExceptionAsync(context, ex);
            }
        }

        //Wrong Endpoint URL
        private async Task HandleNotFoundApiAsync(HttpContext context)
        {
            context.Response.ContentType = "application/json";
          
            var response = new ErrorDetails
            {
                StatusCode = context.Response.StatusCode,
                ErrorMessage = $"The endpoint with url {context.Request.Path} not found",
            }.ToString();
            await context.Response.WriteAsync(response);
        }

        private async Task HandleGlobalExceptionAsync(HttpContext context, Exception ex)
        {

            //1] change Status Code
            context.Response.StatusCode = ex switch
            {
                NotFoundExpection => StatusCodes.Status404NotFound,//id 90 not in db
                (_) => StatusCodes.Status500InternalServerError
            };
            // All Developer Return status code in range of 200 
            //2] change Content Type
            context.Response.ContentType = "application/json";
            //3] Write Response in body
            var response = new ErrorDetails
            {
                StatusCode = context.Response.StatusCode,
                ErrorMessage = ex.Message,
            }.ToString();
            await context.Response.WriteAsync(response);
        }
    }
}
