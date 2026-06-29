using AutoMapper;
using Moq;
using OrderManagement.Application.Services;
using OrderManagement.Domain.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Infrastructure.Repositories;
using System.Linq.Expressions;

namespace OrderManagement.Tests
{
    public class OrderServiceTests
    {
        private readonly Mock<IRepository<Order>> _mockOrderRepository;
        private readonly Mock<IRepository<Client>> _mockClientRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly OrderService _orderService;

        public OrderServiceTests()
        {
            _mockOrderRepository = new Mock<IRepository<Order>>();
            _mockClientRepository = new Mock<IRepository<Client>>();
            _mockMapper = new Mock<IMapper>();
            _orderService = new OrderService(
                _mockOrderRepository.Object,
                _mockClientRepository.Object,
                _mockMapper.Object);
        }

        // ✅ Тест 7: Получение всех заказов с пагинацией
        [Fact]
        public async Task GetOrdersAsync_ShouldReturnPagedOrders()
        {
            // Arrange
            var client = new Client { Id = 1, FirstName = "Иван", LastName = "Петров" };
            var orders = new List<Order>
            {
                new Order { Id = 1, Amount = 1500.50m, ClientId = 1, Status = OrderStatus.Completed },
                new Order { Id = 2, Amount = 2000.00m, ClientId = 1, Status = OrderStatus.Completed }
            };

            var pagedResult = new PagedResult<Order>
            {
                PageNumber = 1,
                PageSize = 10,
                TotalCount = 2,
                TotalPages = 1,
                Items = orders
            };

            _mockOrderRepository
                .Setup(r => r.GetPagedAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<Expression<Func<Order, bool>>>()))
                .ReturnsAsync(pagedResult);

            _mockClientRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(client);

            _mockMapper
                .Setup(m => m.Map<OrderDto>(It.IsAny<Order>()))
                .Returns<Order>(o => new OrderDto
                {
                    Id = o.Id,
                    Amount = o.Amount,
                    Status = o.Status.ToString(),
                    ClientId = o.ClientId,
                    ClientName = $"{client.FirstName} {client.LastName}"
                });

            // Act
            var result = await _orderService.GetOrdersAsync(1, 10, null, null, null, null);

            // Assert
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count());
            Assert.All(result.Items, o => Assert.Equal("Иван Петров", o.ClientName));
        }

        // ✅ Тест 8: Создание заказа с существующим клиентом
        [Fact]
        public async Task CreateOrderAsync_ClientExists_ShouldCreateOrder()
        {
            // Arrange
            var client = new Client { Id = 1, FirstName = "Иван", LastName = "Петров" };
            var createDto = new CreateOrderDto
            {
                Amount = 1500.50m,
                ClientId = 1,
                Status = "Completed",
                OrderDateTime = DateTime.Now
            };

            var order = new Order
            {
                Id = 1,
                Amount = 1500.50m,
                ClientId = 1,
                Status = OrderStatus.Completed,
                OrderDateTime = DateTime.Now
            };

            _mockClientRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(client);

            _mockMapper
                .Setup(m => m.Map<Order>(createDto))
                .Returns(order);

            _mockOrderRepository
                .Setup(r => r.AddAsync(order))
                .Returns(Task.CompletedTask);

            _mockOrderRepository
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            _mockMapper
                .Setup(m => m.Map<OrderDto>(order))
                .Returns(new OrderDto
                {
                    Id = 1,
                    Amount = 1500.50m,
                    ClientId = 1,
                    ClientName = "Иван Петров"
                });

            // Act
            var result = await _orderService.CreateOrderAsync(createDto);

            // Assert
            Assert.Equal(1, result.Id);
            Assert.Equal(1500.50m, result.Amount);
            Assert.Equal("Иван Петров", result.ClientName);
        }

        // ✅ Тест 9: Создание заказа с НЕсуществующим клиентом
        [Fact]
        public async Task CreateOrderAsync_ClientDoesNotExist_ShouldThrowException()
        {
            // Arrange
            var createDto = new CreateOrderDto
            {
                Amount = 1500.50m,
                ClientId = 999,
                Status = "Completed",
                OrderDateTime = DateTime.Now
            };

            _mockClientRepository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Client?)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(
                () => _orderService.CreateOrderAsync(createDto));
        }

        // ✅ Тест 10: Получение заказа по ID
        [Fact]
        public async Task GetOrderByIdAsync_OrderExists_ShouldReturnOrder()
        {
            // Arrange
            var order = new Order
            {
                Id = 1,
                Amount = 1500.50m,
                ClientId = 1,
                Status = OrderStatus.Completed
            };
            var client = new Client { Id = 1, FirstName = "Иван", LastName = "Петров" };

            _mockOrderRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(order);

            _mockClientRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(client);

            _mockMapper
                .Setup(m => m.Map<OrderDto>(order))
                .Returns(new OrderDto
                {
                    Id = 1,
                    Amount = 1500.50m,
                    ClientId = 1,
                    ClientName = "Иван Петров"
                });

            // Act
            var result = await _orderService.GetOrderByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Иван Петров", result.ClientName);
        }

        // ✅ Тест 11: Удаление заказа
        [Fact]
        public async Task DeleteOrderAsync_OrderExists_ShouldDeleteOrder()
        {
            // Arrange
            var order = new Order { Id = 1, Amount = 1500.50m, ClientId = 1 };

            _mockOrderRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(order);

            _mockOrderRepository
                .Setup(r => r.Delete(order));

            _mockOrderRepository
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var exception = await Record.ExceptionAsync(() => _orderService.DeleteOrderAsync(1));

            // Assert
            Assert.Null(exception);
        }
    }
}