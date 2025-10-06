using System.Net;

namespace NZWalksAPI.Middleware
{
    public class ExceptionHandler
    {
        private readonly ILogger<Exception> logger;
        private readonly RequestDelegate next;

        public ExceptionHandler(ILogger<Exception> logger,
            RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (Exception ex)
            {
                var errorId = new Guid();
                //Log this exception 
                logger.LogError(ex, $"{errorId} :  {ex.Message} " );

                //Return a custom error Response
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";
                var error = new
                {
                    Id= errorId,
                    ErrorMessage = "Something went wrong. We are looking forward to this."
                };

                await httpContext.Response.WriteAsJsonAsync(error);
            }
        }
    }
}
