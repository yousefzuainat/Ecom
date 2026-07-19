namespace Ecom.API.Helper
{
    public class ApiException : ResponApi
    {
        public string Details { get; set; }
        public ApiException(int statusCode , string details, string message = null) : base(statusCode, message)
        {

            Details = details;

        }
    }
}
