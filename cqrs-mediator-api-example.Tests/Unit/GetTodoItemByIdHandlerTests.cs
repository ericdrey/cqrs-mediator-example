using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using cqrs_mediator_api_example.Models;
using cqrs_mediator_api_example.Queries;
using cqrs_mediator_api_example.Queries.TodoItems.Handlers;

namespace cqrs_mediator_api_example.Tests.Unit
{
    public class GetTodoItemByIdHandlerTests : IDisposable
    {
        private readonly TodoContext _context;
        private readonly GetTodoItemByIdHandler _handler;

        public GetTodoItemByIdHandlerTests()
        {
            var options = new DbContextOptionsBuilder<TodoContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new TodoContext(options);
            _handler = new GetTodoItemByIdHandler(_context);
        }

        [Fact]
        public async Task Handle_ExistingId_ShouldReturnTodoItemDTO()
        {
            // Arrange
            var todoItem = new TodoItem
            {
                Id = 1,
                Name = "Test Todo",
                IsCompleted = false,
                Secret = "Secret"
            };

            _context.TodoItems.Add(todoItem);
            await _context.SaveChangesAsync();

            var query = new GetTodoItemByIdQuery { Id = 1 };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.Name.Should().Be("Test Todo");
            result.IsCompleted.Should().BeFalse();
        }

        [Fact]
        public async Task Handle_NonExistingId_ShouldReturnNull()
        {
            // Arrange
            var query = new GetTodoItemByIdQuery { Id = 999 };

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}