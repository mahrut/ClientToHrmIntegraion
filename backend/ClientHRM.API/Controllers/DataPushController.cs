using Microsoft.AspNetCore.Mvc;
using ClientHRM.API.Models;
using ClientHRM.API.Services;
using ClientHRM.API.Data; // Added to resolve Voucher type
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace ClientHRM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataPushController : ControllerBase
    {
        private readonly HrmService _hrmService;

        public DataPushController(HrmService hrmService)
        {
            _hrmService = hrmService;
        }
        // EmployeeMaster Endpoints (updated for int id)
        [HttpGet("employees")]
        public async Task<ActionResult<IEnumerable<EmployeeMasterDto>>> GetEmployeeMasters()
        {
            var employees = await _hrmService.GetEmployeeMastersAsync();
            return Ok(employees);
        }

        [HttpGet("employees/{id}")]
        public async Task<ActionResult<EmployeeMasterDto>> GetEmployeeMaster(int id)
        {
            var employee = await _hrmService.GetEmployeeMasterByIdAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        [HttpPost("employees/initial-migration")]
        public async Task<ActionResult> ProcessInitialMigration([FromBody] List<EmployeeMasterDto> employees)
        {
            var result = await _hrmService.ProcessInitialMigrationAsync(employees);
            return Ok(result);
        }

        [HttpPost("EmployeeMaster")]
        public async Task<ActionResult> UploadEmployeeMaster(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { error = "No file uploaded." });
                if (!file.FileName.EndsWith(".xlsx"))
                    return BadRequest(new { error = "Invalid file type. Only .xlsx files are supported." });

                using (var stream = file.OpenReadStream())
                {
                    var result = await _hrmService.ProcessEmployeeExcelAsync(stream);
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UploadEmployeeMaster: {ex.Message}\nStack Trace: {ex.StackTrace}");
                return StatusCode(500, new { error = "An error occurred while processing the file.", details = ex.Message });
            }
        }

        [HttpPut("employees/{id}")]
        public async Task<ActionResult<EmployeeMasterDto>> UpdateEmployeeMaster(int id, [FromBody] EmployeeMasterDto employee)
        {
            var updatedEmployee = await _hrmService.UpdateEmployeeMasterAsync(id, employee);
            if (updatedEmployee == null) return NotFound();
            return Ok(updatedEmployee);
        }

        [HttpDelete("employees/{id}")]
        public async Task<ActionResult> DeleteEmployeeMaster(int id)
        {
            var result = await _hrmService.DeleteEmployeeMasterAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }






        // TerminationType Endpoints
        [HttpGet("terminations")]
        public async Task<ActionResult<IEnumerable<TerminationDto>>> GetTerminationTypes()
        {
            var terminations = await _hrmService.GetTerminationTypesAsync();
            return Ok(terminations);
        }

        [HttpGet("terminations/{id}")]
        public async Task<ActionResult<TerminationDto>> GetTerminationType(Guid id)
        {
            var termination = await _hrmService.GetTerminationTypeByIdAsync(id);
            if (termination == null) return NotFound();
            return Ok(termination);
        }

        [HttpPost("terminations")]
        public async Task<ActionResult> SubmitTermination([FromForm] TerminationDto termination)
        {
            var result = await _hrmService.SubmitTerminationAsync(termination);
            return Ok(result);
        }

        [HttpPut("terminations/{id}")]
        public async Task<ActionResult<TerminationDto>> UpdateTerminationType(Guid id, [FromForm] TerminationDto termination)
        {
            var updatedTermination = await _hrmService.UpdateTerminationTypeAsync(id, termination);
            if (updatedTermination == null) return NotFound();
            return Ok(updatedTermination);
        }

        [HttpDelete("terminations/{id}")]
        public async Task<ActionResult> DeleteTerminationType(Guid id)
        {
            var result = await _hrmService.DeleteTerminationTypeAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // RecruitmentType Endpoints
        [HttpGet("recruitments")]
        public async Task<ActionResult<IEnumerable<RecruitmentDto>>> GetRecruitmentTypes()
        {
            var recruitments = await _hrmService.GetRecruitmentTypesAsync();
            return Ok(recruitments);
        }

        [HttpGet("recruitments/{id}")]
        public async Task<ActionResult<RecruitmentDto>> GetRecruitmentType(Guid id)
        {
            var recruitment = await _hrmService.GetRecruitmentTypeByIdAsync(id);
            if (recruitment == null) return NotFound();
            return Ok(recruitment);
        }

        [HttpPost("recruitments")]
        public async Task<ActionResult> SubmitRecruitment([FromForm] RecruitmentDto recruitment)
        {
            var result = await _hrmService.SubmitRecruitmentAsync(recruitment);
            return Ok(result);
        }

        [HttpPut("recruitments/{id}")]
        public async Task<ActionResult<RecruitmentDto>> UpdateRecruitmentType(Guid id, [FromForm] RecruitmentDto recruitment)
        {
            var updatedRecruitment = await _hrmService.UpdateRecruitmentTypeAsync(id, recruitment);
            if (updatedRecruitment == null) return NotFound();
            return Ok(updatedRecruitment);
        }

        [HttpDelete("recruitments/{id}")]
        public async Task<ActionResult> DeleteRecruitmentType(Guid id)
        {
            var result = await _hrmService.DeleteRecruitmentTypeAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // OverTimeDetail Endpoints
        [HttpGet("overtimes")]
        public async Task<ActionResult<IEnumerable<OvertimeDto>>> GetOverTimeDetails()
        {
            var overtimes = await _hrmService.GetOverTimeDetailsAsync();
            return Ok(overtimes);
        }

        [HttpGet("overtimes/{id}")]
        public async Task<ActionResult<OvertimeDto>> GetOverTimeDetail(Guid id)
        {
            var overtime = await _hrmService.GetOverTimeDetailByIdAsync(id);
            if (overtime == null) return NotFound();
            return Ok(overtime);
        }

        [HttpPost("overtimes")]
        public async Task<ActionResult> SubmitOverTimeDetail([FromForm] OvertimeDto overtime)
        {
            var result = await _hrmService.SubmitOverTimeDetailAsync(overtime);
            return Ok(result);
        }

        [HttpPut("overtimes/{id}")]
        public async Task<ActionResult<OvertimeDto>> UpdateOverTimeDetail(Guid id, [FromForm] OvertimeDto overtime)
        {
            var updatedOvertime = await _hrmService.UpdateOverTimeDetailAsync(id, overtime);
            if (updatedOvertime == null) return NotFound();
            return Ok(updatedOvertime);
        }

        [HttpDelete("overtimes/{id}")]
        public async Task<ActionResult> DeleteOverTimeDetail(Guid id)
        {
            var result = await _hrmService.DeleteOverTimeDetailAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // EmployeePromotionDemotion Endpoints
        [HttpGet("promotions")]
        public async Task<ActionResult<IEnumerable<EmployeePromotionDemotionDto>>> GetEmployeePromotionDemotions()
        {
            var promotions = await _hrmService.GetEmployeePromotionDemotionsAsync();
            return Ok(promotions);
        }

        [HttpGet("promotions/{id}")]
        public async Task<ActionResult<EmployeePromotionDemotionDto>> GetEmployeePromotionDemotion(Guid id)
        {
            var promotion = await _hrmService.GetEmployeePromotionDemotionByIdAsync(id);
            if (promotion == null) return NotFound();
            return Ok(promotion);
        }

        [HttpPost("promotions")]
        public async Task<ActionResult> SubmitPromotion([FromForm] EmployeePromotionDemotionDto promotion)
        {
            var result = await _hrmService.SubmitPromotionAsync(promotion);
            return Ok(result);
        }

        [HttpPut("promotions/{id}")]
        public async Task<ActionResult<EmployeePromotionDemotionDto>> UpdateEmployeePromotionDemotion(Guid id, [FromForm] EmployeePromotionDemotionDto promotion)
        {
            var updatedPromotion = await _hrmService.UpdateEmployeePromotionDemotionAsync(id, promotion);
            if (updatedPromotion == null) return NotFound();
            return Ok(updatedPromotion);
        }

        [HttpDelete("promotions/{id}")]
        public async Task<ActionResult> DeleteEmployeePromotionDemotion(Guid id)
        {
            var result = await _hrmService.DeleteEmployeePromotionDemotionAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // SalaryComponentEarning Endpoints
        [HttpGet("earnings")]
        public async Task<ActionResult<IEnumerable<SalaryComponentEarningDto>>> GetSalaryComponentEarnings()
        {
            var earnings = await _hrmService.GetSalaryComponentEarningsAsync();
            return Ok(earnings);
        }

        [HttpGet("earnings/{id}")]
        public async Task<ActionResult<SalaryComponentEarningDto>> GetSalaryComponentEarning(int id)
        {
            var earning = await _hrmService.GetSalaryComponentEarningByIdAsync(id);
            if (earning == null) return NotFound();
            return Ok(earning);
        }

        [HttpPost("earnings")]
        public async Task<ActionResult> SubmitEarnings([FromForm] SalaryComponentEarningDto earning)
        {
            try
            {
                Console.WriteLine($"Bound DTO: {System.Text.Json.JsonSerializer.Serialize(earning)}");
                if (earning == null)
                {
                    Console.WriteLine("ERROR: earning DTO is null - check FormData fields");
                    return BadRequest("Invalid request data: DTO is null");
                }

                Console.WriteLine("Calling _hrmService.SubmitEarningsAsync...");
                var result = await _hrmService.SubmitEarningsAsync(earning);
                Console.WriteLine("Service call succeeded");
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EXCEPTION in SubmitEarnings: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                return StatusCode(500, new { error = "An error occurred while submitting earnings.", details = ex.Message });
            }
        }

        [HttpPut("earnings/{id}")]
        public async Task<ActionResult<SalaryComponentEarningDto>> UpdateSalaryComponentEarning(int id, [FromForm] SalaryComponentEarningDto earning)
        {
            var updatedEarning = await _hrmService.UpdateSalaryComponentEarningAsync(id, earning);
            if (updatedEarning == null) return NotFound();
            return Ok(updatedEarning);
        }

        [HttpDelete("earnings/{id}")]
        public async Task<ActionResult> DeleteSalaryComponentEarning(int id)
        {
            var result = await _hrmService.DeleteSalaryComponentEarningAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }


        // SalaryComponentDeduction Endpoints (updated for int id, changed [FromForm] to [FromBody] since no file)
        [HttpGet("deductions")]
        public async Task<ActionResult<IEnumerable<SalaryComponentDeductionDto>>> GetSalaryComponentDeductions()
        {
            var deductions = await _hrmService.GetSalaryComponentDeductionsAsync();
            return Ok(deductions);
        }

        [HttpGet("deductions/{id}")]
        public async Task<ActionResult<SalaryComponentDeductionDto>> GetSalaryComponentDeduction(int id)
        {
            var deduction = await _hrmService.GetSalaryComponentDeductionByIdAsync(id);
            if (deduction == null) return NotFound();
            return Ok(deduction);
        }

        [HttpPost("deductions")]
        public async Task<ActionResult> SubmitDeductions([FromBody] SalaryComponentDeductionDto deduction)
        {
            var result = await _hrmService.SubmitDeductionsAsync(deduction);
            return Ok(result);
        }

        [HttpPut("deductions/{id}")]
        public async Task<ActionResult<SalaryComponentDeductionDto>> UpdateSalaryComponentDeduction(int id, [FromBody] SalaryComponentDeductionDto deduction)
        {
            var updatedDeduction = await _hrmService.UpdateSalaryComponentDeductionAsync(id, deduction);
            if (updatedDeduction == null) return NotFound();
            return Ok(updatedDeduction);
        }

        [HttpDelete("deductions/{id}")]
        public async Task<ActionResult> DeleteSalaryComponentDeduction(int id)
        {
            var result = await _hrmService.DeleteSalaryComponentDeductionAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }






        // Bonus Endpoints
        [HttpGet("bonuses")]
        public async Task<ActionResult<IEnumerable<BonusDto>>> GetBonuses()
        {
            var bonuses = await _hrmService.GetBonusesAsync();
            return Ok(bonuses);
        }

        [HttpGet("bonuses/{id}")]
        public async Task<ActionResult<BonusDto>> GetBonus(Guid id)
        {
            var bonus = await _hrmService.GetBonusByIdAsync(id);
            if (bonus == null) return NotFound();
            return Ok(bonus);
        }

        [HttpPost("bonuses")]
        public async Task<ActionResult> SubmitBonus([FromForm] BonusDto bonus)
        {
            var result = await _hrmService.SubmitBonusAsync(bonus);
            return Ok(result);
        }

        [HttpPut("bonuses/{id}")]
        public async Task<ActionResult<BonusDto>> UpdateBonus(Guid id, [FromForm] BonusDto bonus)
        {
            var updatedBonus = await _hrmService.UpdateBonusAsync(id, bonus);
            if (updatedBonus == null) return NotFound();
            return Ok(updatedBonus);
        }

        [HttpDelete("bonuses/{id}")]
        public async Task<ActionResult> DeleteBonus(Guid id)
        {
            var result = await _hrmService.DeleteBonusAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // Penalty Endpoints
        [HttpGet("penalties")]
        public async Task<ActionResult<IEnumerable<PenaltyDto>>> GetPenalties()
        {
            var penalties = await _hrmService.GetPenaltiesAsync();
            return Ok(penalties);
        }

        [HttpGet("penalties/{id}")]
        public async Task<ActionResult<PenaltyDto>> GetPenalty(Guid id)
        {
            var penalty = await _hrmService.GetPenaltyByIdAsync(id);
            if (penalty == null) return NotFound();
            return Ok(penalty);
        }

        [HttpPost("penalties")]
        public async Task<ActionResult> SubmitPenalty([FromForm] PenaltyDto penalty)
        {
            var result = await _hrmService.SubmitPenaltyAsync(penalty);
            return Ok(result);
        }

        [HttpPut("penalties/{id}")]
        public async Task<ActionResult<PenaltyDto>> UpdatePenalty(Guid id, [FromForm] PenaltyDto penalty)
        {
            var updatedPenalty = await _hrmService.UpdatePenaltyAsync(id, penalty);
            if (updatedPenalty == null) return NotFound();
            return Ok(updatedPenalty);
        }

        [HttpDelete("penalties/{id}")]
        public async Task<ActionResult> DeletePenalty(Guid id)
        {
            var result = await _hrmService.DeletePenaltyAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // WorkingDays Endpoints
        [HttpGet("working-days")]
        public async Task<ActionResult<IEnumerable<WorkingDaysDto>>> GetWorkingDays()
        {
            var workingDays = await _hrmService.GetWorkingDaysAsync();
            return Ok(workingDays);
        }

        [HttpGet("working-days/{id}")]
        public async Task<ActionResult<WorkingDaysDto>> GetWorkingDay(Guid id)
        {
            var workingDay = await _hrmService.GetWorkingDayByIdAsync(id);
            if (workingDay == null) return NotFound();
            return Ok(workingDay);
        }

        [HttpPost("working-days")]
        public async Task<ActionResult> SubmitWorkingDays([FromForm] WorkingDaysDto workingDays)
        {
            var result = await _hrmService.SubmitWorkingDaysAsync(workingDays);
            return Ok(result);
        }

        [HttpPut("working-days/{id}")]
        public async Task<ActionResult<WorkingDaysDto>> UpdateWorkingDays(Guid id, [FromForm] WorkingDaysDto workingDays)
        {
            var updatedWorkingDays = await _hrmService.UpdateWorkingDaysAsync(id, workingDays);
            if (updatedWorkingDays == null) return NotFound();
            return Ok(updatedWorkingDays);
        }

        [HttpDelete("working-days/{id}")]
        public async Task<ActionResult> DeleteWorkingDays(Guid id)
        {
            var result = await _hrmService.DeleteWorkingDaysAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // Voucher Endpoints
        [HttpGet("vouchers")]
        public async Task<ActionResult<IEnumerable<VoucherStatusDto>>> GetVouchers([FromQuery] string type)
        {
            var vouchers = await _hrmService.GetVouchers(type);
            return Ok(vouchers);
        }

        [HttpPut("vouchers/{id}/status")]
        public async Task<ActionResult<VoucherStatusDto>> UpdateVoucherStatus(int id, [FromBody] VoucherStatusDto status)
        {
            try
            {
                var updatedVoucher = await _hrmService.UpdateVoucherStatusAsync(id, status);
                return Ok(updatedVoucher);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // Report Endpoints
        [HttpGet("reports/employee-list")]
        public async Task<ActionResult> GetEmployeeListReport()
        {
            var report = await _hrmService.GetEmployeeListReport();
            return Ok(report);
        }

        [HttpGet("reports/attendance")]
        public async Task<ActionResult> GetAttendanceReport()
        {
            var report = await _hrmService.GetAttendanceReport();
            return Ok(report);
        }

        [HttpGet("reports/benefits-deductions")]
        public async Task<ActionResult> GetBenefitsDeductionsReport()
        {
            var report = await _hrmService.GetBenefitsDeductionsReport();
            return Ok(report);
        }

        [HttpGet("reports/salary-reconciliation")]
        public async Task<ActionResult> GetSalaryReconciliationReport()
        {
            var report = await _hrmService.GetSalaryReconciliationReport();
            return Ok(report);
        }

        [HttpGet("reports/generate")]
        public async Task<ActionResult> GenerateReport([FromQuery] string type, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var reportBytes = await _hrmService.GenerateReportAsync(type, startDate, endDate);
            return File(reportBytes, "application/pdf", $"{type}_report.pdf");
        }
    }
}