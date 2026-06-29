using AutoMapper;
using Moq;
using OrderManagement.Application.Services;
using OrderManagement.Domain.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Repositories;
using System.Linq.Expressions;

namespace OrderManagement.Tests
{
    public class ClientServiceTests
    {
        private readonly Mock<IRepository<Client>> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ClientService _clientService;

        public ClientServiceTests()
        {
            _mockRepository = new Mock<IRepository<Client>>();
            _mockMapper = new Mock<IMapper>();
            _clientService = new ClientService(_mockRepository.Object, _mockMapper.Object);
        }

        // ✅ Тест 1: Получение всех клиентов с пагинацией
        [Fact]
        public async Task GetClientsAsync_ShouldReturnPagedClients()
        {
            // Arrange (подготовка данных)
            var clients = new List<Client>
            {
                new Client { Id = 1, FirstName = "Иван", LastName = "Петров", BirthDate = DateTime.Parse("1990-05-15") },
                new Client { Id = 2, FirstName = "Мария", LastName = "Сидорова", BirthDate = DateTime.Parse("1988-12-10") }
            };

            var pagedResult = new PagedResult<Client>
            {
                PageNumber = 1,
                PageSize = 10,
                TotalCount = 2,
                TotalPages = 1,
                Items = clients
            };

            _mockRepository
                .Setup(r => r.GetPagedAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<Expression<Func<Client, bool>>>()))
                .ReturnsAsync(pagedResult);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<ClientDto>>(It.IsAny<IEnumerable<Client>>()))
                .Returns(clients.Select(c => new ClientDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    BirthDate = c.BirthDate
                }));

            // Act (выполнение)
            var result = await _clientService.GetClientsAsync(1, 10, null, null, null);

            // Assert (проверка)
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count());
            Assert.Equal("Иван", result.Items.First().FirstName);
        }

        // ✅ Тест 2: Создание нового клиента
        [Fact]
        public async Task CreateClientAsync_ShouldCreateClient()
        {
            // Arrange
            var createDto = new CreateClientDto
            {
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = DateTime.Parse("1990-05-15")
            };

            var client = new Client
            {
                Id = 1,
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = DateTime.Parse("1990-05-15")
            };

            _mockMapper
                .Setup(m => m.Map<Client>(createDto))
                .Returns(client);

            _mockRepository
                .Setup(r => r.AddAsync(client))
                .Returns(Task.CompletedTask);

            _mockRepository
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            _mockMapper
                .Setup(m => m.Map<ClientDto>(client))
                .Returns(new ClientDto
                {
                    Id = 1,
                    FirstName = "Иван",
                    LastName = "Петров",
                    BirthDate = DateTime.Parse("1990-05-15")
                });

            // Act
            var result = await _clientService.CreateClientAsync(createDto);

            // Assert
            Assert.Equal(1, result.Id);
            Assert.Equal("Иван", result.FirstName);
            Assert.Equal("Петров", result.LastName);
        }

        // ✅ Тест 3: Получение клиента по ID (клиент существует)
        [Fact]
        public async Task GetClientByIdAsync_ClientExists_ShouldReturnClient()
        {
            // Arrange
            var client = new Client
            {
                Id = 1,
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = DateTime.Parse("1990-05-15")
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(client);

            _mockMapper
                .Setup(m => m.Map<ClientDto>(client))
                .Returns(new ClientDto
                {
                    Id = 1,
                    FirstName = "Иван",
                    LastName = "Петров",
                    BirthDate = DateTime.Parse("1990-05-15")
                });

            // Act
            var result = await _clientService.GetClientByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Иван", result.FirstName);
        }

        // ✅ Тест 4: Получение клиента по ID (клиент НЕ существует)
        [Fact]
        public async Task GetClientByIdAsync_ClientDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Client?)null);

            // Act
            var result = await _clientService.GetClientByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        // ✅ Тест 5: Обновление клиента
        [Fact]
        public async Task UpdateClientAsync_ClientExists_ShouldUpdateClient()
        {
            // Arrange
            var updateDto = new UpdateClientDto
            {
                Id = 1,
                FirstName = "Иван Обновленный",
                LastName = "Петров",
                BirthDate = DateTime.Parse("1990-05-15")
            };

            var existingClient = new Client
            {
                Id = 1,
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = DateTime.Parse("1990-05-15")
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(existingClient);

            _mockMapper
                .Setup(m => m.Map(updateDto, existingClient))
                .Callback(() =>
                {
                    existingClient.FirstName = updateDto.FirstName;
                });

            _mockRepository
                .Setup(r => r.Update(existingClient));

            _mockRepository
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            _mockMapper
                .Setup(m => m.Map<ClientDto>(existingClient))
                .Returns(new ClientDto
                {
                    Id = 1,
                    FirstName = "Иван Обновленный",
                    LastName = "Петров",
                    BirthDate = DateTime.Parse("1990-05-15")
                });

            // Act
            var result = await _clientService.UpdateClientAsync(updateDto);

            // Assert
            Assert.Equal("Иван Обновленный", result.FirstName);
        }

        // ✅ Тест 6: Удаление клиента
        [Fact]
        public async Task DeleteClientAsync_ClientExists_ShouldDeleteClient()
        {
            // Arrange
            var client = new Client
            {
                Id = 1,
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = DateTime.Parse("1990-05-15")
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(client);

            _mockRepository
                .Setup(r => r.Delete(client));

            _mockRepository
                .Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var exception = await Record.ExceptionAsync(() => _clientService.DeleteClientAsync(1));

            // Assert
            Assert.Null(exception);
        }
    }
}