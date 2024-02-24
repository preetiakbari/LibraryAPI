using System.Diagnostics.Contracts;
using System.Diagnostics.Contracts;
using System.Security.Claims;
using AutoMapper;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Middleware;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog.Context;

namespace LibraryManagementAPIDemo.Controllers
{
    [Authorize (Roles ="Admin")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _contextAccessor;
        public AuthorController(IAuthorRepository authorRepository, IMapper mapper, IHttpContextAccessor contextAccessor)
        {
            _authorRepository = authorRepository;
            _mapper = mapper;
            _contextAccessor = contextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetAuthors([FromQuery] PagingModel pagingModel, string? search)
        {
            try
            {
                var author = await _authorRepository.GetAuthors(pagingModel, search);
                IEnumerable<GetAuthorDto> map = _mapper.Map<IEnumerable<GetAuthorDto>>(author);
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
        public async Task<IActionResult> GetAuthorById(int id)
        {
            try
            {
                var author = await _authorRepository.GetAuthorById(id);
                GetAuthorDto map = _mapper.Map<GetAuthorDto>(author);
                if (map == null)
                {
                    //return NotFound();
                    throw new NotFoundException("Not Found");
                }
                return Ok(map);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddAuthor([FromForm] AddAuthorDto author)
        {
            try
            {
                LogContext.PushProperty("UserName", _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name));
                Serilog.Log.Information("Author Added");
                var map = _mapper.Map<Author>(author);
                map.Name = author.FirstName + " " + author.LastName;
                _authorRepository.AddAuthor(map);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateAuthor([FromForm] UpdateAuthorDto author)
        {
            try
            {
                var map = _mapper.Map<Author>(author);
                map.Name = author.FirstName + " " + author.LastName;
                _authorRepository.UpdateAuthor(map);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }
        }

        //#region Authorwise Book
        //[HttpGet]
        //public async Task<IActionResult> AuthorWiseBook(string authorName, [FromQuery] PagingModel pagingModel)
        //{
        //    try
        //    {
        //        var author = await _bookRepository.GetBooks(pagingModel);
        //        var author1 = author.Where(a => a.Author.Name.ToLower() == authorName.ToLower()).ToList();

        //        return Ok(author1);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}
        //#endregion
    }
}
