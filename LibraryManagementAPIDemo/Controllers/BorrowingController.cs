using AutoMapper;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;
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
        private readonly IMapper _mapper;
        public BorrowingController(IBorrowingRepository borrowingRepository,IMapper mapper)
        {
            _borrowingRepository = borrowingRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetBorrowing([FromQuery]PagingModel pagingModel, DateTime? fromDate, DateTime? toDate, string? search)
        {
            try
            {
                var borrowing = await _borrowingRepository.GetBorrowing(fromDate,toDate,pagingModel,search);
                IEnumerable<GetBorrowingDto> mapBorrowing = _mapper.Map<IEnumerable<GetBorrowingDto>>(borrowing);
                if (mapBorrowing == null)
                {
                    return NotFound();
                }
                return Ok(mapBorrowing);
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
                GetBorrowingDto mapBorrowing = _mapper.Map<GetBorrowingDto>(borrowing);
                if (mapBorrowing == null)
                {
                    return NotFound();
                }
                return Ok(mapBorrowing);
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
                var mapBorrowing = _mapper.Map<Borrowing>(borrowing);
                _borrowingRepository.AddBorrowing(mapBorrowing);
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
                var mapBorrowing = _mapper.Map<Borrowing>(borrowing);
                _borrowingRepository.UpdateBorrowing(mapBorrowing);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        
    }
}
