using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ClientHRM.API.Services;
using ClientHRM.API.Models;

namespace ClientHRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoucherController : ControllerBase
    {
        private readonly HrmService _hrmService;

        public VoucherController(HrmService hrmService)
        {
            _hrmService = hrmService;
        }

        [HttpGet]
        public async Task<IActionResult> GetVouchers([FromQuery] string type = null)
        {
            var vouchers = await _hrmService.GetVouchers(type);
            return Ok(vouchers);
        }

        [HttpPost("approve/{id}")]
        public async Task<IActionResult> Approve(int id, [FromBody] ApprovalModel model)
        {
            try
            {
                var voucher = await _hrmService.UpdateVoucherStatusAsync(id, new VoucherStatusDto { Status = "Approved", Comments = model.Comments });
                return Ok(voucher);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("reject/{id}")]
        public async Task<IActionResult> Reject(int id, [FromBody] ApprovalModel model)
        {
            try
            {
                var voucher = await _hrmService.UpdateVoucherStatusAsync(id, new VoucherStatusDto { Status = "Rejected", Comments = model.Comments });
                return Ok(voucher);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class ApprovalModel
    {
        public string Comments { get; set; }
        public string ApprovedBy { get; set; }
    }
}