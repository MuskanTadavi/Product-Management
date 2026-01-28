
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Product_Management.Dto.Product;
using Product_Management.Model;
using Product_Management.service.Interface;


namespace Product_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        // POST: api/products
        //[HttpPost]
        //public async Task<IActionResult> Create(ProductCreateDto dto)
        //{
        //    await _productService.CreateAsync(dto);
        //    return Created("", new { message = "Product created successfully" });

        //}
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _productService.CreateAsync(dto);
            return Created("", new { message = "Product created successfully" });
        }



        // PUT: api/products/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDto dto)
        {
            await _productService.UpdateAsync(id, dto);
            return Ok(new { message = "Product updated successfully" });
        }

        // DELETE: api/products/{id} (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _productService.SoftDeleteAsync(id);

            if (!result)
                return NotFound(new { message = "Product not found" });

            return Ok(new { message = "Product deleted successfully" });
        }
    }
}


