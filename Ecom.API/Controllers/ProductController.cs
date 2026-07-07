using AutoMapper;
using Ecom.API.Helper;
using Ecom.Core.DTO;
using Ecom.Core.interfaces;
using Ecom.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{

    public class ProductController : BaseController
    {
        public ProductController(IUnitofWork work, IMapper mapper) : base(work, mapper)
        {

        }

        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var products = await work.ProductRepostiry
                    .GetAllAsync(x=>x.Category , x=>x.Photos);

                var result = mapper.Map<List<ProductDTO>>(products);

                if (products is null)
                {
                    return BadRequest(new ResponApi ( 400 , "No products found"));
                }
            
                return Ok(result);

            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request");
            }



        }

        [HttpGet("GetProductById/{id}")]

        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                var product = await work.ProductRepostiry
                    .GetByIdAsync(id, x => x.Category, x => x.Photos);
                if (product is null)
                {
                    return NotFound(new ResponApi(404, "Product not found"));
                }
                var result = mapper.Map<ProductDTO>(product);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request");
            }
        }

        [HttpPost("AddProducts")]
        public async Task <IActionResult> AddProducts(AddProudctDTO addProudctDTO)
        {
            try
            {
                var result = await work.ProductRepostiry.AddAsync(addProudctDTO);
                if (result)
                {
                    return Ok(new ResponApi(200, "Product added successfully"));
                }
                return BadRequest(new ResponApi(400, "Failed to add product"));
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? $"{ex.Message} Inner Exception: {ex.InnerException.Message}" : ex.Message;
                return BadRequest(new ResponApi (  400 , $"Error adding product: {message}") );
            }

        }


        

    }
}
