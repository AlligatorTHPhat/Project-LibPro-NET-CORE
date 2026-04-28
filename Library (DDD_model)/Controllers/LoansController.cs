

using LibraryApplication.DTOs.Loans;
using LibraryApplication.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library_DDD_model_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _loanService;
        private readonly ICurrentUserService _currentUserService;
        private const string SYSTEM_STAFF_ID = "A559CD4B-58FC-44FF-877D-92662600955C";

        public LoansController(ILoanService loanService, ICurrentUserService currentUserService)
        {
            _loanService = loanService;
            _currentUserService = currentUserService;
        }

        [HttpPost("online")]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> ReaderCreateLoan([FromBody] OnlineLoanRequest request)
        {
            var readerId = _currentUserService.UserId;
            var staffId = Guid.Parse(SYSTEM_STAFF_ID);

            var result = await _loanService.CreateOnlineLoanAsync(request, readerId);
            return Ok(result);
        }

        [HttpPost("counter")]
        [Authorize(Roles = "Librarian")]
        public async Task<IActionResult> StaffCreateLoan([FromBody] DirectLoanRequest request)
        {
            var staffId = _currentUserService.UserId;
            var result = await _loanService.CreateDirectLoanAsync(request, staffId);
            return Ok(result);
        }

        [HttpPost("return/physical/{loanDetailId:guid}")]
        [Authorize(Roles = "Librarian")]
        public async Task<IActionResult> PhysicalReturn(Guid loanDetailId)
        {
            try
            {
                // Service sẽ kiểm tra nếu là sách Digital thì không cho phép trả ở đây
                await _loanService.ReturnPhysicalBookAsync(loanDetailId);
                return Ok(new { Message = "Thủ thư đã xác nhận trả sách vật lý thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // 1. Thêm hàm lấy lịch sử mượn của chính Reader đang đăng nhập
        [HttpGet("my-history")]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetMyHistory()
        {
            var readerId = _currentUserService.UserId;
            // Đảm bảo trong ILoanService đã có hàm GetReaderLoanHistoryAsync
            var result = await _loanService.GetReaderLoanHistoryAsync(readerId);
            return Ok(result);
        }

        // 2. Mở khóa hàm Gia hạn
        [Authorize(Roles = "Reader")]
        [HttpPost("extend/{loanDetailId:guid}")]
        public async Task<IActionResult> ExtendLoan(Guid loanDetailId, [FromQuery] int extraDays = 7)
        {
            try
            {
                await _loanService.ExtendLoanAsync(loanDetailId, extraDays);
                return Ok(new { Message = $"Successfully extended loan by {extraDays} days." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
