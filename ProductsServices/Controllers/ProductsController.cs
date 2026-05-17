using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductsServices.DTO;
using ProductsServices.Interfaces;

namespace ProductsServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpPost("create")]
        public async Task<IActionResult> Create(ProductCreateDTO dto)
        {
            var result = await productService.CreateProduct(dto);
            return StatusCode(result.Code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("update/{id}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDTO dto)
        {
            var result = await productService.UpdateProduct(id, dto);
            return StatusCode(result.Code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await productService.DeleteProduct(id);
            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpGet("product/{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var result = await productService.GetProductById(id);
            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpGet("all-products")]
        public async Task<IActionResult> GetProducts()
        {
            var result = await productService.GetAllProducts();
            return StatusCode(result.Code, result);
        }
    }
}
