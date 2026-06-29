using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Infrastructure.Data;

namespace OrderManagement.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ClientOrderSummaryDto>> GetClientBirthdayOrdersSummaryAsync()
        {
            var clients = await _context.Clients.ToListAsync();
            var orders = await _context.Orders
                .Where(o => o.Status == OrderStatus.Completed)
                .ToListAsync();

            var result = new List<ClientOrderSummaryDto>();

            foreach (var client in clients)
            {
                var birthdayOrders = orders.Where(o =>
                    o.ClientId == client.Id &&
                    o.OrderDateTime.Month == client.BirthDate.Month &&
                    o.OrderDateTime.Day == client.BirthDate.Day);

                result.Add(new ClientOrderSummaryDto
                {
                    ClientId = client.Id,
                    ClientName = $"{client.FirstName} {client.LastName}",
                    TotalAmount = birthdayOrders.Sum(o => o.Amount),
                    OrderCount = birthdayOrders.Count()
                });
            }

            return result.OrderBy(r => r.ClientName).ToList();
        }

        public async Task<List<HourlyAverageCheckDto>> GetHourlyAverageCheckAsync()
        {
            var orders = await _context.Orders
                .Where(o => o.Status == OrderStatus.Completed)
                .ToListAsync();

            var result = new List<HourlyAverageCheckDto>();

            for (int hour = 0; hour < 24; hour++)
            {
                var hourOrders = orders.Where(o => o.OrderDateTime.Hour == hour);
                var avgCheck = hourOrders.Any() ? hourOrders.Average(o => o.Amount) : 0;

                result.Add(new HourlyAverageCheckDto
                {
                    Hour = hour,
                    AverageCheck = Math.Round(avgCheck, 2),
                    OrderCount = hourOrders.Count()
                });
            }

            return result.OrderByDescending(r => r.AverageCheck).ToList();
        }
    }
}