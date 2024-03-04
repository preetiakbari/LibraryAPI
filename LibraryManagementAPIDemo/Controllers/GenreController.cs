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
using LibraryManagementAPIDemo.Middleware;


namespace LibraryManagementAPIDemo.Controllers
{
   // [Authorize(Roles = "Admin")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GenreController : ControllerBase
    {
        private readonly IGenreRepository _genreRepository;
        private readonly IMapper _mapper;
        public GenreController(IGenreRepository genreRepository, IMapper mapper)
        {
            _genreRepository = genreRepository;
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
                    throw new NotFoundException("Genre Not Found");
                }
                return Ok(mapGenre);
            }
            catch(Exception)
            {
                throw;
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetGenreById(int id)
        {
            try
            {
                var genre = await _genreRepository.GetGenreById(id);
                IEnumerable<GetGenreDto> mapGenre = _mapper.Map<IEnumerable<GetGenreDto>>(genre);
                if (mapGenre == null)
                {
                    throw new NotFoundException("Genre Not Found");
                }
                return Ok(mapGenre);
            }
            catch(Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddGenre([FromForm]AddGenreDto genre)
        {
            try
            {
                var mapGenre = _mapper.Map<Genre>(genre);
                await _genreRepository.AddGenre(mapGenre);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateGenre([FromForm]UpdateGenreDto genre)
        {
            try
            {
                var mapGenre = _mapper.Map<Genre>(genre);
                await _genreRepository.UpdateGenre(mapGenre);
                return NoContent();
            }
           catch(Exception)
            {
                throw;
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
        //        throw;
        //    }
        //}

    }
}
