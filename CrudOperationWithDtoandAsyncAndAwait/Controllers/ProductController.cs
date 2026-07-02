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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAll();
            return Ok(products);
        }

        //ActionResult<T> is used to return a response with a specific type T, allowing you to return both success and error responses with appropriate status codes.
    }
}
