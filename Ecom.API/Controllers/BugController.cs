using AutoMapper;
using Ecom.Core.Entity.Product;
using Ecom.Core.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    //just for test 
    
    public class BugController : BaseController
    {
        public BugController(IUnitofWork work, IMapper mapper) : base(work, mapper)
        {
        }

        [HttpGet("not-found")]
        public  async Task<ActionResult> GetNotFound()
        {
            var category = await work.CatergoryRepostiry.GetByIdAsync(100000);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        [HttpGet("server-error")]
        public async Task<ActionResult> GetServerError()
        {
            var category = await work.CatergoryRepostiry.GetByIdAsync(100000);
            category.Name = ""; 
            return Ok(category);
        }

      

        [HttpGet("bad-request/{id}")]
        public async Task<ActionResult> GetBadRequest(int id)
        {
            
            return Ok();
        }


        [HttpGet("bad-request")]
        public async Task<ActionResult> GetBadRequest( )
        {

            return BadRequest();
        }



    }
}
