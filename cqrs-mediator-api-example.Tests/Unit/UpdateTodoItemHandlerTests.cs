using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using cqrs_mediator_api_example.Models;
using cqrs_mediator_api_example.Commands.TodoItems;
using cqrs_mediator_api_example.Commands.TodoItems.Handlers;

namespace cqrs_mediator_api_example.Tests.Unit
{
    public class UpdateTodoItemHandlerTests : IDisposable
    {
        private readonly TodoContext _context;
        private readonly UpdateTodoItemHandler _handler;

        public UpdateTodoItemHandlerTests()
        {
            var options = new DbContextOptionsBuilder<TodoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TodoContext(options);
            _handler = new UpdateTodoItemHandler(_context);
        }

        [Fact]
        public async Task Handle_ExistingItem_ShouldUpdateSuccessfully()
        {
            // Arrange
            var existingItem = new TodoItem
            {
                Id = 1,
                Name = "Original Name",
                IsCompleted = false,
                Secret = "Original Secret"
            };

            _context.TodoItems.Add(existingItem);
            await _context.SaveChangesAsync();

            var command = new UpdateTodoItemCommand
            {
                Id = 1,
                Name = "Updated Name",
                IsCompleted = true
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("Updated Name");
            result.IsCompleted.Should().BeTrue();

            // Verify database update
            var updatedItem = await _context.TodoItems.FindAsync(1L);
            updatedItem.Name.Should().Be("Updated Name");
            updatedItem.Secret.Should().Be("New secret value!");
        }

        [Fact]
        public async Task Handle_NonExistingItem_ShouldReturnNull()
        {
            // Arrange
            var command = new UpdateTodoItemCommand
            {
                Id = 999,
                Name = "Non-existing",
                IsCompleted = true
            };

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}