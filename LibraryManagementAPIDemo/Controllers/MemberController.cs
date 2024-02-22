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
    [Authorize]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        public MemberController(IMemberRepository memberRepository, IMapper mapper)
        {
            _mapper = mapper;
            _memberRepository = memberRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetMembers([FromQuery] PagingModel pagingModel, string? search)
        {
            try
            {
                var member = await _memberRepository.GetMembers(pagingModel, search);
                IEnumerable<GetMemberDto> map = _mapper.Map<IEnumerable<GetMemberDto>>(member);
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
        public async Task<IActionResult> GetMemberById(int id)
        {
            try
            {
                var member = _memberRepository.GetMemberById(id);
                GetMemberDto map = _mapper.Map<GetMemberDto>(member);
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
        public async Task<IActionResult> AddMember([FromForm]AddMemberDto member)
        {
            try
            {
                var map = _mapper.Map<Member>(member);
                map.Name = member.FirstName + " " + member.LastName;
                _memberRepository.AddMember(map);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateMember([FromForm]UpdateMemberDto member)
        {
            try
            {
                var map = _mapper.Map<Member>(member);
                map.Name = member.FirstName + " " + member.LastName;
                _memberRepository.UpdateMember(map);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        
        

    }
}
