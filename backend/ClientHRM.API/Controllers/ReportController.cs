using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ClientHRM.API.Services;

namespace ClientHRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly HrmService _hrmService;

        public ReportController(HrmService hrmService)
        {
            _hrmService = hrmService;
        }

        [HttpGet("employee-list")]
        public async Task<IActionResult> GetEmployeeList()
        {
            var report = await _hrmService.GetEmployeeListReport();
            return Ok(report);
        }

        [HttpGet("attendance")]
        public async Task<IActionResult> GetAttendanceReport()
        {
            var report = await _hrmService.GetAttendanceReport();
            return Ok(report);
        }

        [HttpGet("benefits-deductions")]
        public async Task<IActionResult> GetBenefitsDeductionsReport()
        {
            var report = await _hrmService.GetBenefitsDeductionsReport();
            return Ok(report);
        }

        [HttpGet("salary-reconciliation")]
        public async Task<IActionResult> GetSalaryReconciliationReport()
        {
            var report = await _hrmService.GetSalaryReconciliationReport();
            return Ok(report);
        }

        [HttpGet("download/{type}")]
        public async Task<IActionResult> DownloadReport(string type)
        {
            var pdfBytes = await _hrmService.GenerateReportAsync(type, null, null);
            return File(pdfBytes, "application/pdf", $"{type}-report.pdf");
        }
    }
}