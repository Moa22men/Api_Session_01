using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModels;

namespace Api_Session_01.Factories
{
    public static class ApiResponseFactory
    {
        public static IActionResult GenerateApiValidationErrorsResponse(ActionContext context)
        {
            var errors = context.ModelState
                .Where(m => m.Value?.Errors.Any() == true)
                .SelectMany(m => m.Value!.Errors.Select(e => $"{m.Key}: {e.ErrorMessage}"))
                .ToList();

            var response = new ErrorToReturn()
            {
                StatusCode = StatusCodes.Status400BadRequest,
                ErrorMessage = "Validation Failed",
                Errors = errors
            };

            return new BadRequestObjectResult(response);
        }
    }
}