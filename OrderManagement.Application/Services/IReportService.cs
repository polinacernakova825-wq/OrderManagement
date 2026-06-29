using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OrderManagement.Domain.DTOs;

namespace OrderManagement.Application.Services
{
    public interface IReportService
    {
        Task<List<ClientOrderSummaryDto>> GetClientBirthdayOrdersSummaryAsync();
        Task<List<HourlyAverageCheckDto>> GetHourlyAverageCheckAsync();
    }
}
