using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using OrderManagement.Domain.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Infrastructure.Repositories;
using System.Linq.Expressions;

namespace OrderManagement.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Client> _clientRepository;
        private readonly IMapper _mapper;

        public OrderService(IRepository<Order> orderRepository, IRepository<Client> clientRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _clientRepository = clientRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<OrderDto>> GetOrdersAsync(int pageNumber, int pageSize, decimal? amount, DateTime? orderDateTime, string? status, int? clientId)
        {
            Expression<Func<Order, bool>>? filter = null;

            if (amount.HasValue || orderDateTime.HasValue || !string.IsNullOrEmpty(status) || clientId.HasValue)
            {
                filter = o =>
                    (!amount.HasValue || o.Amount == amount.Value) &&
                    (!orderDateTime.HasValue || o.OrderDateTime.Date == orderDateTime.Value.Date) &&
                    (string.IsNullOrEmpty(status) || o.Status == Enum.Parse<OrderStatus>(status, true)) &&
                    (!clientId.HasValue || o.ClientId == clientId.Value);
            }

            var pagedResult = await _orderRepository.GetPagedAsync(pageNumber, pageSize, filter);

            var orderDtos = new List<OrderDto>();
            foreach (var order in pagedResult.Items)
            {
                var client = await _clientRepository.GetByIdAsync(order.ClientId);
                var orderDto = _mapper.Map<OrderDto>(order);
                orderDto.ClientName = client != null ? $"{client.FirstName} {client.LastName}" : "Unknown";
                orderDtos.Add(orderDto);
            }

            return new PagedResult<OrderDto>
            {
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalCount = pagedResult.TotalCount,
                TotalPages = pagedResult.TotalPages,
                Items = orderDtos
            };
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                return null;

            var client = await _clientRepository.GetByIdAsync(order.ClientId);
            var orderDto = _mapper.Map<OrderDto>(order);
            orderDto.ClientName = client != null ? $"{client.FirstName} {client.LastName}" : "Unknown";
            return orderDto;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto orderDto)
        {
            var client = await _clientRepository.GetByIdAsync(orderDto.ClientId);
            if (client == null)
                throw new Exception($"Client with ID {orderDto.ClientId} not found");

            var order = _mapper.Map<Order>(orderDto);
            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            var result = _mapper.Map<OrderDto>(order);
            result.ClientName = $"{client.FirstName} {client.LastName}";
            return result;
        }

        public async Task<OrderDto> UpdateOrderAsync(UpdateOrderDto orderDto)
        {
            var order = await _orderRepository.GetByIdAsync(orderDto.Id);
            if (order == null)
                throw new Exception($"Order with ID {orderDto.Id} not found");

            var client = await _clientRepository.GetByIdAsync(orderDto.ClientId);
            if (client == null)
                throw new Exception($"Client with ID {orderDto.ClientId} not found");

            _mapper.Map(orderDto, order);
            _orderRepository.Update(order);
            await _orderRepository.SaveChangesAsync();

            var result = _mapper.Map<OrderDto>(order);
            result.ClientName = $"{client.FirstName} {client.LastName}";
            return result;
        }

        public async Task DeleteOrderAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                throw new Exception($"Order with ID {id} not found");

            _orderRepository.Delete(order);
            await _orderRepository.SaveChangesAsync();
        }
    }
}
