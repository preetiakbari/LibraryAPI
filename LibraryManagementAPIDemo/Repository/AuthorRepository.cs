using LibraryManagementAPIDemo.Contexts;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Middleware;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPIDemo.Repository
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryContext _context;
        private readonly ILogger<AuthorRepository> _logger;
        public AuthorRepository(LibraryContext context, ILogger<AuthorRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<IList<Author>> GetAuthors(PagingModel pagingModel, string? search)
        {
            
                IList<Author> author = await _context.Author.Where(a => search == null || a.Name.ToLower().Contains(search.ToLower()) || a.Nationality.ToLower().Contains(search.ToLower())).ToListAsync();

                int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
                int TotalPages = (int)Math.Ceiling(author.Count() / (double)pagingModel.PageSize);


                IList<Author> items = author.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                                 .Take(pagingModel.PageSize)
                                                 .ToList();
              
                return items;
          
        }
        public async Task<Author> GetAuthorById(int id)
        {
            try
            {
                Author author = await _context.Author.Where(m => m.Id == id).FirstOrDefaultAsync() ?? throw new NotFoundException("Author Not Found");

                //if(author == null)
                //{
                //    throw new NotFoundException("Author Not Found");
                //}
                return author;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task AddAuthor(Author author)
        {
            await _context.Author.AddAsync(author);
            CustomLog.LogObject(_context, _logger);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAuthor(Author author)
        {
            //var customLog = new CustomLog();
            //var authorEntry = _context.Entry(author);
            _context.Author.Update(author);
            CustomLog.LogObject(_context, _logger);
            await _context.SaveChangesAsync();
        }
    }
}
