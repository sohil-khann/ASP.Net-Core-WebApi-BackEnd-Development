using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using WebDemo.Controllers;
using WebDemo.DTOs;
using WebDemo.Models;
using WebDemo.Tests.TestHelpers;

namespace WebDemo.Tests
{
    public class CollaboratorsControllerTests
    {
        [Test]
        public async Task AddCollaborator_ShouldReturnOk()
        {
            using var dbContext = TestFactory.CreateDbContext(Guid.NewGuid().ToString());
            dbContext.Users.Add(new User { Id = 1, FirstName = "Demo", LastName = "User", Email = "demo@example.com", PasswordHash = "hash" });
            dbContext.Notes.Add(new Note { Id = 1, UserId = 1, Title = "Title", Description = "Description" });
            await dbContext.SaveChangesAsync();

            CollaboratorsController controller = new CollaboratorsController(TestFactory.CreateCollaboratorService(dbContext));
            controller.ControllerContext = TestFactory.CreateControllerContext(1);

            IActionResult result = await controller.AddCollaborator(1, new AddCollaboratorRequestDto
            {
                CollaboratorEmail = "friend@example.com"
            });

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}
