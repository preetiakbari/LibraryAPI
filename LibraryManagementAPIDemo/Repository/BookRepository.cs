using AutoMapper;
using LibraryManagementAPIDemo.Contexts;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPIDemo.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryContext _context;
        private readonly IMapper _mapper;
        public BookRepository(LibraryContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetBookDto>> GetBooks(PagingModel pagingModel, string? search)
        {
            IEnumerable<Book> book = await _context.Book
                                .Include(a => a.Author)
                                .Include(g => g.Genre)
                                .Where(a => search == null || a.Title.ToLower().Contains(search.ToLower())).ToListAsync();

            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(book.Count() / (double)pagingModel.PageSize);

            IEnumerable<Book> items = book.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();

            IEnumerable<GetBookDto> map = _mapper.Map<IEnumerable<GetBookDto>>(items);
            if (!map.Any())
            {
                return null;
            }
            return map;
        }
        public async Task<GetBookDto> GetBookById(int id)
        {
            Book book = _context.Book.Where(m => m.Id == id)
                       .Include(a => a.Author)
                       .Include(g => g.Genre).FirstOrDefault();
            GetBookDto map = _mapper.Map<GetBookDto>(book);
            return map;
        }
        public async Task<string> AddBook(AddBookDto book)
        {
            if (book == null)
            {
                return "Upload book image";
            };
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

            _context.Book.Add(mapBook);
            await _context.SaveChangesAsync();

            return "Book Added Successfully";
        }

        public async Task<String> UpdateBook(UpdateBookDto book)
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
            
            _context.Book.Update(map);
            _context.SaveChanges();
            return "Book Updated Succesfully";
        }
        //public async Task<IEnumerable<GetBookDto>> Search(string search)
        //{
        //    IEnumerable<Book> book = _context.Book
        //        .Where(a => a.Title.ToLower().Contains(search.ToLower()));

        //    IEnumerable<GetBookDto> map = _mapper.Map<IEnumerable<GetBookDto>>(book);
        //    if (!map.Any())
        //    {
        //        return null;
        //    }
        //    return map;
        //}
        
    }
}
