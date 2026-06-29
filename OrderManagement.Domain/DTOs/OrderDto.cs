using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.Domain.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDateTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
    }

    public class CreateOrderDto
    {
        public decimal Amount { get; set; }
        public DateTime OrderDateTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ClientId { get; set; }
    }

    public class UpdateOrderDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDateTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ClientId { get; set; }
    }
}
