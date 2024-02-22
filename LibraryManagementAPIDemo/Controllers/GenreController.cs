using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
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
        public GenreController(IGenreRepository genreRepository, IBookRepository bookRepository)
        {
            _genreRepository = genreRepository;
            _bookRepository = bookRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetGenres([FromQuery]PagingModel pagingModel, string? search)
        {
            try
            {
                var member = await _genreRepository.GetGenres(pagingModel,search);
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
        [HttpGet]
        public async Task<IActionResult> GetGenreById(int id)
        {
            try
            {
                var genre = _genreRepository.GetGenreById(id);
                if (genre == null)
                {
                    return NotFound();
                }
                return Ok(genre);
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
                _genreRepository.AddGenre(genre);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateGenre([FromForm]int id,[FromForm]AddGenreDto genre)
        {
            try
            {
                _genreRepository.UpdateGenre(id,genre);
                return NoContent();
            }
           catch(Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Search(string searchGenre)
        {
            try
            {
                var genre = _genreRepository.Search(searchGenre);
                return Ok(genre);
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
