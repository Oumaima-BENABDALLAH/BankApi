using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Customers.Api.Middleware
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger ) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
          

            int status;
            string title;
            if(exception is DuplicateEmailException)
            {
                status = StatusCodes.Status409Conflict;
                title = "Confilt";
            }
            else
            {
                status = StatusCodes.Status500InternalServerError;
                title = "Erreur interne";
            }
            logger.LogError(exception, "Une erreur serveur est survenue");
            httpContext.Response.StatusCode = status;

            await httpContext.Response.WriteAsJsonAsync(new

                ProblemDetails
            {
                Status =status,
                Title = title,
                Detail = status == 500 ?"Une error serveur est survenue" : exception.Message
            },
            cancellationToken);
            return true;
        }
    }
}
