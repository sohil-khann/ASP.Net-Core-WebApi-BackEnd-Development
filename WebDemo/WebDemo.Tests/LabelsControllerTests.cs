using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using WebDemo.Controllers;
using WebDemo.DTOs;
using WebDemo.Models;
using WebDemo.Tests.TestHelpers;

namespace WebDemo.Tests
{
    public class LabelsControllerTests
    {
        [Test]
        public async Task CreateLabel_ShouldReturnOk()
        {
            using var dbContext = TestFactory.CreateDbContext(Guid.NewGuid().ToString());
            dbContext.Users.Add(new User { Id = 1, FirstName = "Demo", LastName = "User", Email = "demo@example.com", PasswordHash = "hash" });
            await dbContext.SaveChangesAsync();

            LabelsController controller = new LabelsController(TestFactory.CreateLabelService(dbContext));
            controller.ControllerContext = TestFactory.CreateControllerContext(1);

            IActionResult result = await controller.CreateLabel(new CreateLabelRequestDto
            {
                Name = "Work"
            });

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}
