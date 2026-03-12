using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;



namespace Demo02.Controllers
{
    [ApiController]

    [Route("[controller]")]
    
public class TestController: ControllerBase
    {
        private readonly IServer _server;

        public TestController(IServer server )
        {
            _server = server;
        }

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            var proc = Process.GetCurrentProcess();

            return Ok(new
            {
                message = "Hosting Info",
                pid = Environment.ProcessId,
                process = proc.ProcessName,
                serverType = _server.GetType().Name,
                machine = Environment.MachineName
            });
        }
    }
}