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
    public class GenreController : ControllerBase
    {
        private readonly IGenreRepository _genreRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;
        public GenreController(IGenreRepository genreRepository, IBookRepository bookRepository, IMapper mapper)
        {
            _genreRepository = genreRepository;
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetGenres([FromQuery]PagingModel pagingModel, string? search)
        {
            try
            {
                var member = await _genreRepository.GetGenres(pagingModel,search);
                IEnumerable<GetGenreDto> mapGenre = _mapper.Map<IEnumerable<GetGenreDto>>(member);
                if (mapGenre == null)
                {
                    return NotFound();
                }
                return Ok(mapGenre);
            }
            catch(Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetGenreById(int id)
        {
            try
            {
                var genre = _genreRepository.GetGenreById(id);
                GetGenreDto mapGenre = _mapper.Map<GetGenreDto>(genre);
                if (mapGenre == null)
                {
                    return NotFound();
                }
                return Ok(mapGenre);
            }
            catch(Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddGenre([FromForm]AddGenreDto genre)
        {
            try
            {
                var mapGenre = _mapper.Map<Genre>(genre);
                _genreRepository.AddGenre(mapGenre);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateGenre([FromForm]UpdateGenreDto genre)
        {
            try
            {
                var mapGenre = _mapper.Map<Genre>(genre);
                _genreRepository.UpdateGenre(mapGenre);
                return NoContent();
            }
           catch(Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        
        //[HttpGet]
        //public async Task<IActionResult> GenreWiseBook(string genreBook, [FromQuery] PagingModel pagingModel)
        //{
        //    try
        //    {
        //        var genre = await _bookRepository.GetBooks(pagingModel);
        //        var genre1 = genre.Where(g => g.Genre.Name.ToLower() == genreBook.ToLower()).ToList();
        //        return Ok(genre1);
        //    }
        //   catch(Exception)
        //    {
        //        throw new BadHttpRequestException("Bad request");
        //    }
        //}

    }
}
