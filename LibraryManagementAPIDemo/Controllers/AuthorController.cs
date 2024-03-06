using System.Diagnostics.Contracts;
using System.Diagnostics.Contracts;
using System.Security.Claims;
using AutoMapper;
using LibraryManagementAPIDemo.Contexts;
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
    //[Authorize (Roles ="Admin")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IMapper _mapper;
        public AuthorController(IAuthorRepository authorRepository, IMapper mapper)
        {
            _authorRepository = authorRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAuthors([FromQuery] PagingModel pagingModel, string? search)
        {
            try
            {
                var author = await _authorRepository.GetAuthors(pagingModel, search);
                IList<GetAuthorDto> map = _mapper.Map<IList<GetAuthorDto>>(author);
                if (map.Count() == 0)
                {
                    //return NotFound(map);
                    throw new NotFoundException("Authors data is empty");

                }
                return Ok(map);
        }
            catch (Exception)
            {
                throw;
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
                    throw new NotFoundException("Author Not Found");
                }
                return Ok(map);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddAuthor([FromForm] AddAuthorDto authordto)
        {
            try
            {
                var map = _mapper.Map<Author>(authordto);
                map.Name = authordto.FirstName + " " + authordto.LastName;
                await _authorRepository.AddAuthor(map);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateAuthor([FromForm] UpdateAuthorDto authordto)
        {
            try
            {
                var existAuthor = await _authorRepository.GetAuthorById(authordto.Id);


                if (existAuthor != null)
                {
                    existAuthor.UpdateAuthor(authordto.FirstName, authordto.LastName, authordto.Nationality);

                    //existAuthor.Name = author.FirstName + " " + author.LastName;
                    //existAuthor.Nationality = author.Nationality;

                    //existAuthor = _mapper.Map<Author>(authordto);
                    //var map = _mapper.Map<Author>(author);
                    //existAuthor.Name = authordto.FirstName + " " + authordto.LastName; notworking

                    await _authorRepository.UpdateAuthor(existAuthor);
                    return NoContent();
                }
                else
                {
                    throw new BadRequestException("Author was not Found");
                }
                
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
