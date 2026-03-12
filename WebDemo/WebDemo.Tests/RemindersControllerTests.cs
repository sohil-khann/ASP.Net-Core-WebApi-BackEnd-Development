using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using WebDemo.Controllers;
using WebDemo.DTOs;
using WebDemo.Models;
using WebDemo.Tests.TestHelpers;

namespace WebDemo.Tests
{
    public class RemindersControllerTests
    {
        [Test]
        public async Task AddReminder_ShouldReturnOk()
        {
            using var dbContext = TestFactory.CreateDbContext(Guid.NewGuid().ToString());
            dbContext.Users.Add(new User { Id = 1, FirstName = "Demo", LastName = "User", Email = "demo@example.com", PasswordHash = "hash" });
            dbContext.Notes.Add(new Note { Id = 1, UserId = 1, Title = "Title", Description = "Description" });
            await dbContext.SaveChangesAsync();

            RemindersController controller = new RemindersController(TestFactory.CreateNoteService(dbContext));
            controller.ControllerContext = TestFactory.CreateControllerContext(1);

            IActionResult result = await controller.AddReminder(1, new CreateReminderRequestDto
            {
                ReminderTime = DateTime.UtcNow.AddDays(1)
            });

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}
