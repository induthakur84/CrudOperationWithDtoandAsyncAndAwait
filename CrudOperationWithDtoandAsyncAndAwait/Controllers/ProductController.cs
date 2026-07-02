using CrudOperationWithDtoandAsyncAndAwait.DTO;
using CrudOperationWithDtoandAsyncAndAwait.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace CrudOperationWithDtoandAsyncAndAwait.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAll();
            return Ok(products);
        }

        //ActionResult<T> is used to return a response with a specific type T, allowing you to return both success and error responses with appropriate status codes.

        [HttpGet("GetById")]
        public async Task<ActionResult<ProductGetDto>> GetById(int id)
        {
            var product = await _productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost("Add")]
        public async Task<ActionResult<ProductGetDto>> Create(ProductCreateDto productCreateDto)
        {
            var createdProduct = await _productService.Create(productCreateDto);
             return createdProduct;
        }

        [HttpPut("Update")]
        public async Task<ActionResult<ProductGetDto>> Update(ProductUpdateDto productUpdateDto)
        {
            var updatedProduct = await _productService.Update(productUpdateDto);
            if (updatedProduct == null)
            {
                return NotFound();
            }
            return Ok(updatedProduct);
        }
        [HttpDelete("Delete")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var isDeleted = await _productService.Delete(id);
            if (!isDeleted)
            {
                return false;
            }
            return true;
        }
    }
}
