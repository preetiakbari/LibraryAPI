using AutoMapper;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPIDemo.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;
        private readonly IBorrowingRepository _borrwingRepository;
        private readonly IFileReadBytesRepository _fileReadBytesRepository;
        private readonly IMapper _mapper;
        public BookController(IBookRepository bookRepository, IBorrowingRepository borrowingRepository, IFileReadBytesRepository fileReadBytesRepository, IMapper mapper)
        {
            _borrwingRepository = borrowingRepository;
            _bookRepository = bookRepository;
            _fileReadBytesRepository = fileReadBytesRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks([FromQuery] PagingModel pagingModel, string? search)
        {
            try
            {
                var book = await _bookRepository.GetBooks(pagingModel,search);
                IEnumerable<GetBookDto> map = _mapper.Map<IEnumerable<GetBookDto>>(book);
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
        public async Task<IActionResult> GetBookById(int id)
        {
            try
            {
                var book = await _bookRepository.GetBookById(id);
                GetBookDto map = _mapper.Map<GetBookDto>(book);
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
        public async Task<IActionResult> AddBook([FromForm] AddBookDto book)
        {
            try
            {
                await _bookRepository.AddBook(book);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateBook([FromForm] UpdateBookDto book)
        {
            try
            {
                await _bookRepository.UpdateBook(book);
                return NoContent();
            }
            catch (Exception)
            {
                throw new BadHttpRequestException("Bad request");
            }
        }
       
        [HttpGet]
        public async Task<IActionResult> BookAvailable(string Title, [FromQuery] PagingModel pagingModel, DateTime? fromDate, DateTime? toDate,string? search)
        {
            var totalBook = await _bookRepository.GetBooks(pagingModel,search);
            var totalBook1 = totalBook.Where(b => b.Title.ToLower() == Title.ToLower()).FirstOrDefault().TotalCopies;
            var availableBook = await _borrwingRepository.GetBorrowing(fromDate, toDate, pagingModel,search);
            var availableBook1 = availableBook.Where(b => b.Book.Title.ToLower() == Title.ToLower() &&
                                                b.ReturnDate == null).Count();

            var book = totalBook1 - availableBook1;
            return Ok($"Total Available Book : {book}");

        }
        [HttpGet]
        public async Task<string> DownloadFile(string url)
        {
            string result = await _fileReadBytesRepository.DownloadFile(url);
            return result;
        }

    }
}
