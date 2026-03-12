// Models/Product.cs

using Microsoft.AspNetCore.Mvc;

namespace MyFirstAPI.Models
{
    // DTO - Object used to transfer data between layers
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    // Request DTO - Used when creating a product
    public class CreateProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
    }

    // Response DTO - Used when returning product data
    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}



//// Different routing approaches

//// 1. Attribute Routing (Recommended)
//[Route("api/[controller]")]  // Uses controller name
//[Route("api/products")]      // Explicit route

//// 2. Route Parameters
//[HttpGet("{id}")]                    // api/products/5
//[HttpGet("{id}/reviews")]            // api/products/5/reviews
//[HttpGet("{id:int}")]                // Constraint: id must be integer
//[HttpGet("{name:alpha}")]            // Constraint: name must be alphabetic
//[HttpGet("{id:min(1)}")]             // Constraint: id must be >= 1

//// 3. Query Parameters
//[HttpGet]
//public IActionResult Get([FromQuery] string name, [FromQuery] int? age)
//{
//    // api/products?name=laptop&age=5
//}

//// 4. Multiple Routes
//[HttpGet("all")]
//[HttpGet("list")]
//public IActionResult GetAll()
//{
//    // Both api/products/all and api/products/list work
//}