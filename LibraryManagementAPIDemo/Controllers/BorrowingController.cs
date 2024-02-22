using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Repository;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPIDemo.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BorrowingController : ControllerBase
    {
        private readonly IBorrowingRepository _borrowingRepository;
        public BorrowingController(IBorrowingRepository borrowingRepository)
        {
            _borrowingRepository = borrowingRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetBorrowing([FromQuery]PagingModel pagingModel, DateTime? fromDate, DateTime? toDate, string? search)
        {
            try
            {
                var borrowing = await _borrowingRepository.GetBorrowing(fromDate,toDate,pagingModel,search);
                if (borrowing == null)
                {
                    return NotFound();
                }
                return Ok(borrowing);
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetBorrowingById(int id)
        {
            try
            {
                var borrowing = _borrowingRepository.GetBorrowingById(id);
                if (borrowing == null)
                {
                    return NotFound();
                }
                return Ok(borrowing);
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddBorrowing([FromForm] AddBorrowingDto borrowing)
        {
            try
            {
                _borrowingRepository.AddBorrowing(borrowing);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateBorrowing([FromForm] UpdateBorrowingDto borrowing)
        {
            try
            {
                _borrowingRepository.UpdateBorrowing(borrowing);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        
    }
}
