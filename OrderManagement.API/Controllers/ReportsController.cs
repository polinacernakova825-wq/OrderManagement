using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Services;

namespace OrderManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("client-birthday-summary")]
        public async Task<IActionResult> GetClientBirthdayOrdersSummary()
        {
            var result = await _reportService.GetClientBirthdayOrdersSummaryAsync();
            return Ok(result);
        }

        [HttpGet("hourly-average-check")]
        public async Task<IActionResult> GetHourlyAverageCheck()
        {
            var result = await _reportService.GetHourlyAverageCheckAsync();
            return Ok(result);
        }
    }
}