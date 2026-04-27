using LibraryDomain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library__DDD_model_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Librarian")]
    public class PublishersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public PublishersController(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var publishers = await _unitOfWork.Publishers.GetAllAsync();
            // Trả về dữ liệu tối giản cho Select Box
            return Ok(publishers.Select(p => new { p.Id, p.Name }));
        }
    }
}
