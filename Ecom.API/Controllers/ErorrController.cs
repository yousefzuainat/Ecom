using Ecom.API.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("errors/{statusCode}")]
    [ApiController]
    public class ErorrController : ControllerBase
    {
        [HttpGet]

        public IActionResult Error(int statusCode)
        {
            return new ObjectResult(new ResponApi(statusCode));
        }
    }
}
