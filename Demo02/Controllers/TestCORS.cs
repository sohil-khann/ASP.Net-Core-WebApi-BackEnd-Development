using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;



namespace Demo02.Controllers
{
    [ApiController]
    [Route("/[controller]")]
    [EnableCors("AllowAll")]
public class TestCORS: ControllerBase
    {
        [HttpGet("test-cors")]
        public IActionResult M1()
        {
            return Ok("CORS is working!");
        }

    }
    
    }