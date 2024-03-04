using AutoMapper;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using LibraryManagementAPIDemo.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPIDemo.Controllers
{
   // [Authorize]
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
                    throw new NotFoundException("Member Not Found");
                }
                return Ok(map);
            }
            catch (Exception) 
            { 
                throw;
            }
        }
        [HttpGet]   
        public async Task<IActionResult> GetMemberById(int id)
        {
            try
            {
                var member = await _memberRepository.GetMemberById(id);
                IEnumerable<GetMemberDto> map = _mapper.Map<IEnumerable<GetMemberDto>>(member);
                if (map == null)
                {
                    throw new NotFoundException("Member Not Found");
                }
                return Ok(map);
            }
           catch(Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddMember([FromForm]AddMemberDto member)
        {
            try
            {
                var map = _mapper.Map<Member>(member);
                map.Name = member.FirstName + " " + member.LastName;
                await _memberRepository.AddMember(map);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateMember([FromForm]UpdateMemberDto member)
        {
            try
            {
                var map = _mapper.Map<Member>(member);
                map.Name = member.FirstName + " " + member.LastName;
                await _memberRepository.UpdateMember(map);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        

    }
}
