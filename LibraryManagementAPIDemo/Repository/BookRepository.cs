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
        public async Task<IEnumerable<Book>> GetBooks(PagingModel pagingModel, string? search)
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

            if (!items.Any())
            {
                return null;
            }
            return items;
        }
        public async Task<Book> GetBookById(int id)
        {
            Book book = _context.Book.Where(m => m.Id == id)
                       .Include(a => a.Author)
                       .Include(g => g.Genre).FirstOrDefault();
            
            return book;
        }
        public async Task<string> AddBook(Book book)
        {
            if (book == null)
            {
                return "Upload book image";
            };
            await _context.Book.AddAsync(book);
            await _context.SaveChangesAsync();
            return "Book Added Successfully";
        }

        public async Task<String> UpdateBook(Book book)
        {
            _context.Book.Update(book);
            await _context.SaveChangesAsync(); ;
            return "Book Updated Succesfully";
        }
       
        
    }
}
