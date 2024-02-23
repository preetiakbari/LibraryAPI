using AutoMapper;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;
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
                throw;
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
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddBook([FromForm] AddBookDto book)
        {
            try
            {
                var mapBook = _mapper.Map<Book>(book);


                if (book.formFile is not null)
                {
                    var directoryPath = Directory.GetCurrentDirectory() + "\\uploads";

                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    var filePath = Path.Combine(directoryPath, book.formFile.FileName);

                    using (var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.ReadWrite))
                    {
                        await book.formFile.CopyToAsync(stream);
                    }

                    mapBook.BookImage = filePath;
                }
                await _bookRepository.AddBook(mapBook);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateBook([FromForm] UpdateBookDto book)
        {
            try
            {
                var map = _mapper.Map<Book>(book);
                if (book.formFile is not null)
                {
                    var directoryPath = Directory.GetCurrentDirectory() + "\\uploads";

                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    var filePath = Path.Combine(directoryPath, book.formFile.FileName);

                    using (var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.ReadWrite))
                    {
                        await book.formFile.CopyToAsync(stream);
                    }

                    map.BookImage = filePath;
                }
                await _bookRepository.UpdateBook(map);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }
        }
       
        [HttpGet]
        public async Task<IActionResult> BookAvailable(string Title, [FromQuery] PagingModel pagingModel, DateTime? fromDate, DateTime? toDate,string? search)
        {
            try
            {
                var totalBook = await _bookRepository.GetBooks(pagingModel, search);
                var totalBook1 = totalBook.Where(b => b.Title.ToLower() == Title.ToLower()).FirstOrDefault().TotalCopies;
                var availableBook = await _borrwingRepository.GetBorrowing(fromDate, toDate, pagingModel, search);
                var availableBook1 = availableBook.Where(b => b.Book.Title.ToLower() == Title.ToLower() &&
                                                    b.ReturnDate == null).Count();

                var book = totalBook1 - availableBook1;
                return Ok($"Total Available Book : {book}");
            }
            catch (Exception)
            {

                throw;
            }

        }
        [HttpGet]
        public async Task<string> DownloadFile(string url)
        {
            try
            {
                string result = await _fileReadBytesRepository.DownloadFile(url);
                return result;
            }
            catch (Exception)
            {

                throw;
            }
        }

    }
}
