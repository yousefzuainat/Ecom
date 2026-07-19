namespace Ecom.API.Helper
{
    public class ApiException : ResponApi
    {
        public string Details { get; set; }
        public ApiException(int statusCode, string message = null , string details) : base(statusCode, message)
        {
            Details = details;

        }
    }
}
