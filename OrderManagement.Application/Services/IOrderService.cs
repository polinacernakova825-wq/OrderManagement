using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OrderManagement.Domain.DTOs;

namespace OrderManagement.Application.Services
{
    public interface IOrderService
    {
        Task<PagedResult<OrderDto>> GetOrdersAsync(int pageNumber, int pageSize, decimal? amount, DateTime? orderDateTime, string? status, int? clientId);
        Task<OrderDto?> GetOrderByIdAsync(int id);
        Task<OrderDto> CreateOrderAsync(CreateOrderDto orderDto);
        Task<OrderDto> UpdateOrderAsync(UpdateOrderDto orderDto);
        Task DeleteOrderAsync(int id);
    }
}