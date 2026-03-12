using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;
using WebDemo.Controllers;
using WebDemo.DTOs;
using WebDemo.Models;
using WebDemo.Tests.TestHelpers;

namespace WebDemo.Tests
{
    public class NotesControllerTests
    {
        [Test]
        public async Task CreateNote_ShouldReturnOk()
        {
            using var dbContext = TestFactory.CreateDbContext(Guid.NewGuid().ToString());
            dbContext.Users.Add(new User { Id = 1, FirstName = "Demo", LastName = "User", Email = "demo@example.com", PasswordHash = "hash" });
            await dbContext.SaveChangesAsync();

            NotesController controller = new NotesController(TestFactory.CreateNoteService(dbContext));
            controller.ControllerContext = TestFactory.CreateControllerContext(1);

            IActionResult result = await controller.CreateNote(new CreateNoteRequestDto
            {
                Title = "Title",
                Description = "Description"
            });

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetAllNotes_ShouldReturnOk()
        {
            using var dbContext = TestFactory.CreateDbContext(Guid.NewGuid().ToString());
            dbContext.Users.Add(new User { Id = 1, FirstName = "Demo", LastName = "User", Email = "demo@example.com", PasswordHash = "hash" });
            dbContext.Notes.Add(new Note { Id = 1, UserId = 1, Title = "Title", Description = "Description" });
            await dbContext.SaveChangesAsync();

            NotesController controller = new NotesController(TestFactory.CreateNoteService(dbContext));
            controller.ControllerContext = TestFactory.CreateControllerContext(1);

            IActionResult result = await controller.GetAllNotes();

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}
