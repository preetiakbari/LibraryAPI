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
                        .Where(a => search == null || a.Title.ToLower().Contains(search.ToLower()) || a.Author.Name.ToLower().Contains(search.ToLower()) || 
                          a.Genre.Name.ToLower().Contains(search.ToLower()))
                        .AsNoTracking()
                        .ToListAsync();

            foreach (var result in book)
            {
                int availableBook = await _context.Borrowing.Where(b => b.BookId == result.Id && b.IsReturned == false).CountAsync();
                int totalCopies = result.TotalCopies;

                int totalAvailableBook = totalCopies - availableBook;
                result.AvailableBook = totalAvailableBook.ToString(); // Assuming AvailableBook is a property of Book entity
            }

            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(book.Count() / (double)pagingModel.PageSize);

            IEnumerable<Book> items = book.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();

            return items;
        }
        public async Task<Book> GetBookById(int id)
        {
            Book book = _context.Book.Where(m => m.Id == id)
                       .Include(a => a.Author)
                       .Include(g => g.Genre).FirstOrDefault();
            
            return book;
        }
        public async Task AddBook(Book book)
        {
            await _context.Book.AddAsync(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBook(Book book)
        {
            _context.Book.Update(book);
            await _context.SaveChangesAsync(); 
        }
       
        
    }
}
