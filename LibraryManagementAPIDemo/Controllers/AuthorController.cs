using System.Diagnostics.Contracts;
using System.Diagnostics.Contracts;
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
    [Authorize (Roles ="Admin")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;
        public AuthorController(IAuthorRepository authorRepository, IBookRepository bookRepository, IMapper mapper)
        {
            _authorRepository = authorRepository;
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAuthors([FromQuery] PagingModel pagingModel, string? search)
        {
            try
            {
                var author = await _authorRepository.GetAuthors(pagingModel, search);
                IEnumerable<GetAuthorDto> map = _mapper.Map<IEnumerable<GetAuthorDto>>(author);
                if (author == null)
                {
                    return NotFound();
                }
                return Ok(author);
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
                    return NotFound();
                }
                return Ok(map);
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddAuthor([FromForm] AddAuthorDto author)
        {
            try
            {
                var map = _mapper.Map<Author>(author);
                map.Name = author.FirstName + " " + author.LastName;
                _authorRepository.AddAuthor(map);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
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
                throw new BadHttpRequestException("Bad request");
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
        //        throw new BadHttpRequestException("Bad request");
        //    }
        //}
        //#endregion
    }
}
