namespace Ecom.API.Helper
{
    public class ResponApi
    {
        public int StatusCode { get; set; }

       public String? Message { get; set; }

        private string GetMessageFromStatusCode(int statusCode)
        {
            return statusCode switch
            {
                200 => "Done",
                201 => "Created",
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                500 => "Internal Server Error",
                _ => "Unknown Status Code"
            };
        }
        public ResponApi(int statusCode, string message=null)
        {
            StatusCode = statusCode;
            Message= message ?? GetMessageFromStatusCode(statusCode); //if message is null then get the default message from the status code
        }
    }
}
