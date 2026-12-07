using AndelEnergiHovedopgave.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RestServiceAndelEnergi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerFlowStatisticsController : Controller
    {
        private readonly ICustomerFlowStatistics _customerFlowStatistics;
        public CustomerFlowStatisticsController(ICustomerFlowStatistics customerFlowStatistics)
        {
            _customerFlowStatistics = customerFlowStatistics;
        }


        // GET: CustomerFlowStatistics/Details/5
        [HttpGet("statistics/{eventTypeId}")]
        public ActionResult <Dictionary<DateTime, double>> GetStatistics(int eventTypeId)
        {
            var statistics = _customerFlowStatistics.CalculatePercentageForLast12Months(eventTypeId);
            if (statistics.Count == 0) return NoContent();
            return Ok(statistics);
        }

    }
}
