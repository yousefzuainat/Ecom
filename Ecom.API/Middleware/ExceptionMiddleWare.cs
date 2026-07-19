using Azure;
using Ecom.API.Helper;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Memory;
using System.Net;
using System.Text.Json;

namespace Ecom.API.Middleware
{
    public class ExceptionMiddleWare
    {
        private readonly RequestDelegate next;

        private readonly IMemoryCache memoryCache;

        private readonly TimeSpan rateLimtWindow=TimeSpan.FromSeconds(30);

        public ExceptionMiddleWare(RequestDelegate next, IMemoryCache memoryCache)
        {
            this.next = next;
            this.memoryCache = memoryCache;
        }


        public async Task InvokeAsync(HttpContext context) {

            try
            {
                ApplySecurity(context);

                if (IsRequestAllowed(context)==false)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;//429
                    context.Response.ContentType = "application/json";
                    var respone = new ApiException((int)HttpStatusCode.TooManyRequests, "To many requests . plase try agen later ");

                    await context.Response.WriteAsJsonAsync(respone);
                    return;
                }
                await next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode=(int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                var respone = new ApiException((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace);
                var json = JsonSerializer.Serialize(respone);

                await context.Response.WriteAsync(json);
            }

        }

        private bool IsRequestAllowed(HttpContext context) {

            var ip = context.Connection.RemoteIpAddress.ToString(); // to get ip 

            var cachkey =$"Rate {ip}";

            var dateNow=DateTime.Now;

            //use memory memoryCache not the database
            //timesTamp : last time for request

            var (timesTamp, count) = memoryCache.GetOrCreate(cachkey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = rateLimtWindow;
                return (timesTamp: dateNow, count: 0);
            });


            if (dateNow- timesTamp < rateLimtWindow)
            {
                if (count >= 8)
                {
                    return false;
                }
                memoryCache.Set(cachkey, (timesTamp, count += 1),rateLimtWindow);
            }
            else
            {
                memoryCache.Set(cachkey, (timesTamp, count = 1), rateLimtWindow);
            }

            return true;
        }


        private void ApplySecurity(HttpContext context) {

            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-XSS-Protection"] = "1;mode=blok";
            context.Response.Headers["X-Frame-Options"] = "DEN";
        
        }
    
    
    }
}
