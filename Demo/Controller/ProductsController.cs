// Controllers/ProductsController.cs (Enhanced)

using Microsoft.AspNetCore.Mvc;
using MyFirstAPI.Models;

namespace MyFirstAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // Simulated database (in-memory list)
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99m,
                         Description = "Gaming Laptop", CreatedDate = DateTime.Now },
            new Product { Id = 2, Name = "Phone", Price = 699.99m,
                         Description = "Smartphone", CreatedDate = DateTime.Now }
        };

        // GET: api/products
        [HttpGet]
        public ActionResult<IEnumerable<ProductResponseDto>> GetAllProducts()
        {
            // Convert to DTO to hide sensitive information
            var productDtos = _products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            }).ToList();

            return Ok(productDtos);
        }

        // GET: api/products/1
        [HttpGet("{id}")]
        public ActionResult<ProductResponseDto> GetProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound($"Product with ID {id} not found");

            var productDto = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };

            return Ok(productDto);
        }

        // POST: api/products
        [HttpPost]
        public ActionResult<ProductResponseDto> CreateProduct(
            [FromBody] CreateProductDto createDto)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(createDto.Name))
                return BadRequest("Product name is required");

            if (createDto.Price <= 0)
                return BadRequest("Price must be greater than zero");

            // Create new product
            var product = new Product
            {
                Id = _products.Select(p => p.Id).DefaultIfEmpty(0).Max() + 1,
                Name = createDto.Name,
                Price = createDto.Price,
                Description = createDto.Description,
                CreatedDate = DateTime.Now
            };

            _products.Add(product);

            var responseDto = new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };

            // Return 201 Created with location header
            return CreatedAtAction(
                nameof(GetProduct),
                new { id = product.Id },
                responseDto
            );
        }

        // PUT: api/products/1
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id,
            [FromBody] CreateProductDto updateDto)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound($"Product with ID {id} not found");

            // Update properties
            product.Name = updateDto.Name;
            product.Price = updateDto.Price;
            product.Description = updateDto.Description;

            return NoContent();
        }

        // DELETE: api/products/1
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound($"Product with ID {id} not found");

            _products.Remove(product);

            return NoContent();
        }

        // SEARCH: api/products/search?name=laptop
        [HttpGet("search")]
        public ActionResult<IEnumerable<ProductResponseDto>> SearchProducts(
            [FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Ok(new List<ProductResponseDto>());

            var products = _products
                .Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                })
                .ToList();

            return Ok(products);
        }
    }
}




//// Controllers/ProductsController.cs

//using Microsoft.AspNetCore.Mvc;

//namespace MyFirstAPI.Controllers
//{
//    // ApiController attribute enables API-specific features
//    [ApiController]
//    // Route defines the base URL pattern
//    [Route("api/[controller]")]  // Results in: api/products
//    public class ProductsController : ControllerBase
//    {
//        // GET: api/products
//        [HttpGet]
//        public IActionResult GetAllProducts()
//        {
//            var products = new List<string> { "Laptop", "Phone", "Tablet" };
//            return Ok(products);  // Returns 200 OK with data
//        }

//        // GET: api/products/5
//        [HttpGet("{id}")]
//        public IActionResult GetProductById(int id)
//        {
//            if (id <= 0)
//                return BadRequest("Invalid ID");  // 400 Bad Request

//            if (id > 100)
//                return NotFound();  // 404 Not Found

//            return Ok($"Product {id}");  // 200 OK
//        }

//        // POST: api/products
//        [HttpPost]
//        public IActionResult CreateProduct([FromBody] string productName)
//        {
//            if (string.IsNullOrEmpty(productName))
//                return BadRequest("Product name is required");

//            // In real app, save to database here
//            return CreatedAtAction(
//                nameof(GetProductById),
//                new { id = 1 },
//                productName
//            );  // Returns 201 Created
//        }

//        // PUT: api/products/5
//        [HttpPut("{id}")]
//        public IActionResult UpdateProduct(int id, [FromBody] string productName)
//        {
//            if (string.IsNullOrEmpty(productName))
//                return BadRequest("Product name is required");

//            // Update logic here
//            return NoContent();  // 204 No Content
//        }

//        // DELETE: api/products/5
//        [HttpDelete("{id}")]
//        public IActionResult DeleteProduct(int id)
//        {
//            // Delete logic here
//            return NoContent();  // 204 No Content
//        }
//    }
//}