using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using WebDemo.Controllers;
using WebDemo.DTOs;
using WebDemo.Tests.TestHelpers;

namespace WebDemo.Tests
{
    public class AuthControllerTests
    {
        [Test]
        public async Task Register_ShouldReturnOk_WhenUserIsNew()
        {
            using var dbContext = TestFactory.CreateDbContext(Guid.NewGuid().ToString());
            AuthController controller = new AuthController(TestFactory.CreateAuthService(dbContext));

            RegisterRequestDto request = new RegisterRequestDto
            {
                FirstName = "Demo",
                LastName = "User",
                Email = "demo@example.com",
                Password = "Password@123"
            };

            IActionResult result = await controller.Register(request);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task Login_ShouldReturnOk_WhenCredentialsAreCorrect()
        {
            using var dbContext = TestFactory.CreateDbContext(Guid.NewGuid().ToString());
            AuthController controller = new AuthController(TestFactory.CreateAuthService(dbContext));
            controller.ControllerContext = TestFactory.CreateControllerContext(1);

            await controller.Register(new RegisterRequestDto
            {
                FirstName = "Demo",
                LastName = "User",
                Email = "demo@example.com",
                Password = "Password@123"
            });

            IActionResult result = await controller.Login(new LoginRequestDto
            {
                Email = "demo@example.com",
                Password = "Password@123"
            });

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}
