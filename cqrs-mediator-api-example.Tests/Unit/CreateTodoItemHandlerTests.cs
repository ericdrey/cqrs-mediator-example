using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using cqrs_mediator_api_example.Models;
using cqrs_mediator_api_example.Commands.TodoItems.Handlers;
using cqrs_mediator_api_example.Commands.TodoItems;

namespace cqrs_mediator_api_example.Tests.Unit
{
    public class CreateTodoItemHandlerTests : IDisposable
    {
        private readonly TodoContext _context;
        private readonly CreateTodoItemHandler _handler;

        public CreateTodoItemHandlerTests()
        {
            var options = new DbContextOptionsBuilder<TodoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TodoContext(options);
            _handler = new CreateTodoItemHandler(_context);
        }

        [Fact]
        public async Task Handle_ValidCommand_ShouldCreateTodoItem()
        {
            // Arrange
            var command = new CreateTodoItemCommand
            {
                Name = "Test Todo",
                IsCompleted = false
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("Test Todo");
            result.IsCompleted.Should().BeFalse();
            result.Id.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task Handle_ValidCommand_ShouldPersistToDatabase()
        {
            // Arrange
            var command = new CreateTodoItemCommand
            {
                Name = "Persistent Todo",
                IsCompleted = true
            };

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            var savedItem = await _context.TodoItems.FirstAsync();
            savedItem.Name.Should().Be("Persistent Todo");
            savedItem.IsCompleted.Should().BeTrue();
            savedItem.Secret.Should().Be("This is a secret!");
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
