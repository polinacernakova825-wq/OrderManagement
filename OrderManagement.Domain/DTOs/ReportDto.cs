using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.Domain.DTOs
{
    public class ClientOrderSummaryDto
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public int OrderCount { get; set; }
    }

    public class HourlyAverageCheckDto
    {
        public int Hour { get; set; }
        public decimal AverageCheck { get; set; }
        public int OrderCount { get; set; }
    }
}