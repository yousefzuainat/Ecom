using Ecom.API.Helper;
using System.Net;
using System.Text.Json;

namespace Ecom.API.Middleware
{
    public class ExceptionMiddleWare
    {
        private readonly RequestDelegate next;

        public ExceptionMiddleWare(RequestDelegate next)
        {
            this.next = next;
        }


        public async Task InvokeAsAsync(HttpContext context) {

            try
            {
                next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode=(int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var respone = new ApiException((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace);
                var json = JsonSerializer(respone);

               await context.Response.WriteAsync(json);
            }

        }
    }
}
