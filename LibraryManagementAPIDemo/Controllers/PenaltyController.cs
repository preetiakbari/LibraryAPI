using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPIDemo.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PenaltyController : ControllerBase
    {

        private readonly IPenaltyRepository _penaltyRepository;
        public PenaltyController(IPenaltyRepository penaltyRepository)
        {
            _penaltyRepository = penaltyRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPenalty([FromQuery]PagingModel pagingModel)
        {
            try
            {
                var penalty =  await _penaltyRepository.GetPenalty(pagingModel);
                if (penalty == null)
                {
                    return NotFound();
                }
                return Ok(penalty);
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetPenaltyById(int id)
        {
            try
            {
                var penalty = _penaltyRepository.GetPenaltyById(id);
                if (penalty == null)
                {
                    return NotFound();
                }
                return Ok(penalty);
            }
            catch(Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddPenalty([FromForm] AddPenaltyDto penalty)
        {
            try
            {
                _penaltyRepository.AddPenalty(penalty);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdatePenalty([FromForm] UpdatePenaltyDto penalty)
        {
            try
            {
                _penaltyRepository.UpdatePenalty(penalty);
                return NoContent();
            }
            catch(Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
      

    }
}
