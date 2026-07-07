using AutoMapper;
using Ecom.API.Helper;
using Ecom.Core.DTO;
using Ecom.Core.Entity.Product;
using Ecom.Core.interfaces;
using Ecom.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
  
    public class CategoriesController: BaseController
    {
        public CategoriesController(IUnitofWork work, IMapper mapper) : base(work, mapper)
        {

        }

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAllCategories()
        {

            try
            {
                var categories = await work.CatergoryRepostiry.GetAllAsync();
                if (categories is null)
                {
                    return BadRequest(new ResponApi(400, "No categories found"));
                }
                    return Ok(new ResponApi(200, "Categories retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the database: {ex.Message}");
            }

        }

        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var category = await work.CatergoryRepostiry.GetByIdAsync(id);
                if (category is null)
                {
                    return NotFound(new ResponApi(404, "Category not found"));
                }
                return Ok(new ResponApi(200, "Category retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data from the database: {ex.Message}");
            }
        }

        [HttpPost("AddCategory")]
        public async Task<IActionResult> AddCategories(CategoryDTO categoryDTO)
        {
            try
            {
                Category category = mapper.Map<Category>(categoryDTO);

                await work.CatergoryRepostiry.AddAsync(category);
                return Ok(new ResponApi(201, "Category added successfully"));
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, $"Error adding category to the database: {ex.Message}");
            }


        }

        [HttpPut("UpdateCategory/{id}")]
        public async Task<IActionResult> UpdateCategory( CategoryDTO categoryDTO , int id)
        {
            try
            {
               var category = await work.CatergoryRepostiry.GetByIdAsync(id);
                if (category is null)
                {
                    return NotFound(new ResponApi(404, "Category not found"));
                }
                mapper.Map(categoryDTO, category);
                await work.CatergoryRepostiry.UpdateAsync(category);
                return Ok(new ResponApi(200, "Category updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating category in the database: {ex.Message}");
            }
        }

        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var category = await work.CatergoryRepostiry.GetByIdAsync(id);
                if (category is null)
                {
                    return NotFound(new ResponApi(404, "Category not found"));
                }
                await work.CatergoryRepostiry.DeleteAsync(id);
                return Ok(new ResponApi(200, "Category deleted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting category from the database: {ex.Message}");
            }
        }

    }
}

