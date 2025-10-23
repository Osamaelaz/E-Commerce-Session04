using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace ECommerce.API.Factories
{
    public class ApiResponseFactory
    {
        //for Bad Request Response Model
        public static IActionResult CustumValidationErrorResponse(ActionContext context)
        {
            //context ==> errors , Key
            //context.ModelState  ==> <string, ModelStateEntry>
            //Key ==> Field Name
            //ModelStateEntry ==> Errors collection ==> Error Message
            //var errors = context.ModelState

            var errors = context.ModelState.
                Where(error => error.Value?.Errors.Any() == true).Select(error => new VaildationError()
                {
                    Field = error.Key,
                    Errors = error.Value?.Errors.Select(error => error.ErrorMessage) ?? new List<string>()
                });
            var response = new VaildationErrorResponse()
            {
                Errors = errors,
                statusCode = StatusCodes.Status400BadRequest,
                ErrorMessage = "One or More validation error happened"
            };
            return new BadRequestObjectResult(response);
        }
    }
}
