using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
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
        public MemberController(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetMembers([FromQuery] PagingModel pagingModel)
        {
            try
            {
                var member = await _memberRepository.GetMembers(pagingModel);
                if(member == null)
                {
                    return NotFound();
                }
                return Ok(member);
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
                if (member == null)
                {
                    return NotFound();
                }
                return Ok(member);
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
                _memberRepository.AddMember(member);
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
                _memberRepository.UpdateMember(member);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Search(string searchMember)
        {
            try
            {
                var member = _memberRepository.Search(searchMember);
                return Ok(member);
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        

    }
}
