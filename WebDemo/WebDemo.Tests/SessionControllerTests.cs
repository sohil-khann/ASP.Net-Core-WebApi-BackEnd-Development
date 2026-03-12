using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using NUnit.Framework;
using WebDemo.Controllers;
using WebDemo.Tests.TestHelpers;

namespace WebDemo.Tests
{
    public class SessionControllerTests
    {
        [Test]
        public async Task GetSession_ShouldReturnOk()
        {
            SessionController controller = new SessionController(TestFactory.CreateCacheService());
            controller.ControllerContext = TestFactory.CreateControllerContext(1);
            controller.HttpContext.Session.SetString("UserEmail", "demo@example.com");
            controller.HttpContext.Session.SetString("LoginTime", DateTime.UtcNow.ToString("O"));

            IActionResult result = await controller.GetSession();

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}
