using Xunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MediatR;
using cqrs_mediator_api_example.Models;
using cqrs_mediator_api_example.Commands.TodoItems;
using cqrs_mediator_api_example.Queries;
using cqrs_mediator_api_example.Commands.TodoItems.Handlers;

namespace cqrs_mediator_api_example.Tests.Integration
{
    public class TodoItemsIntegrationTests : IDisposable
    {
        private readonly ServiceProvider _serviceProvider;
        private readonly IMediator _mediator;
        private readonly TodoContext _context;

        public TodoItemsIntegrationTests()
        {
            var services = new ServiceCollection();

            // Configure In-Memory Database
            services.AddDbContext<TodoContext>(options =>
                options.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()));

            // Configure MediatR
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateTodoItemHandler).Assembly));

            _serviceProvider = services.BuildServiceProvider();
            _mediator = _serviceProvider.GetRequiredService<IMediator>();
            _context = _serviceProvider.GetRequiredService<TodoContext>();
        }

        [Fact]
        public async Task CreateAndRetrieveTodoItem_ShouldWorkEndToEnd()
        {
            // Arrange
            var createCommand = new CreateTodoItemCommand
            {
                Name = "Integration Test Todo",
                IsCompleted = false
            };

            // Act - Create
            var createdItem = await _mediator.Send(createCommand);

            // Act - Retrieve
            var getQuery = new GetTodoItemByIdQuery { Id = createdItem.Id };
            var retrievedItem = await _mediator.Send(getQuery);

            // Assert
            retrievedItem.Should().NotBeNull();
            retrievedItem.Id.Should().Be(createdItem.Id);
            retrievedItem.Name.Should().Be("Integration Test Todo");
            retrievedItem.IsCompleted.Should().BeFalse();
        }

        [Fact]
        public async Task CreateUpdateDeleteFlow_ShouldWorkCorrectly()
        {
            // Arrange & Act - Create
            var createCommand = new CreateTodoItemCommand
            {
                Name = "Todo to Update",
                IsCompleted = false
            };
            var createdItem = await _mediator.Send(createCommand);

            // Act - Update
            var updateCommand = new UpdateTodoItemCommand
            {
                Id = createdItem.Id,
                Name = "Updated Todo",
                IsCompleted = true
            };
            var updatedItem = await _mediator.Send(updateCommand);

            // Act - Delete
            var deleteCommand = new DeleteTodoItemCommand { Id = createdItem.Id };
            var deletedItem = await _mediator.Send(deleteCommand);

            // Assert
            updatedItem.Should().NotBeNull();
            updatedItem.Name.Should().Be("Updated Todo");
            updatedItem.IsCompleted.Should().BeTrue();

            deletedItem.Should().NotBeNull();
            deletedItem.Id.Should().Be(createdItem.Id);

            // Verify item is deleted
            var getQuery = new GetTodoItemByIdQuery { Id = createdItem.Id };
            var retrievedItem = await _mediator.Send(getQuery);
            retrievedItem.Should().BeNull();
        }

        [Fact]
        public async Task GetAllTodoItems_WithMultipleItems_ShouldReturnAll()
        {
            // Arrange - Create multiple items
            var item1 = await _mediator.Send(new CreateTodoItemCommand { Name = "Item 1", IsCompleted = false });
            var item2 = await _mediator.Send(new CreateTodoItemCommand { Name = "Item 2", IsCompleted = true });
            var item3 = await _mediator.Send(new CreateTodoItemCommand { Name = "Item 3", IsCompleted = false });

            // Act
            var getAllQuery = new GetAllTodoItemsQuery();
            var allItems = await _mediator.Send(getAllQuery);

            // Assert
            allItems.Should().HaveCount(3);
            allItems.Should().Contain(x => x.Name == "Item 1");
            allItems.Should().Contain(x => x.Name == "Item 2");
            allItems.Should().Contain(x => x.Name == "Item 3");
        }

        public void Dispose()
        {
            _context.Dispose();
            _serviceProvider.Dispose();
        }
    }
}