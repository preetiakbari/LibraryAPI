using AutoMapper;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;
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
        private readonly IMapper _mapper;
        public PenaltyController(IPenaltyRepository penaltyRepository, IMapper mapper)
        {
            _penaltyRepository = penaltyRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPenalty([FromQuery]PagingModel pagingModel, string? search)
        {
            try
            {
                var penalty =  await _penaltyRepository.GetPenalty(pagingModel, search);
                IEnumerable<GetPenaltyDto> map = _mapper.Map<IEnumerable<GetPenaltyDto>>(penalty);
                if (map == null)
                {
                    return NotFound();
                }
                return Ok(map);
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
                GetPenaltyDto map = _mapper.Map<GetPenaltyDto>(penalty);
                if (map == null)
                {
                    return NotFound();
                }
                return Ok(map);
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
                var map = _mapper.Map<Penalty>(penalty);
                _penaltyRepository.AddPenalty(map);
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
                var map = _mapper.Map<Penalty>(penalty);
                _penaltyRepository.UpdatePenalty(map);
                return NoContent();
            }
            catch(Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
      

    }
}
