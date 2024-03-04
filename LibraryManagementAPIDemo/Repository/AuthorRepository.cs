using LibraryManagementAPIDemo.Contexts;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPIDemo.Repository
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryContext _context;
        public AuthorRepository(LibraryContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Author>> GetAuthors(PagingModel pagingModel, string? search)
        {
            IEnumerable<Author> author = await _context.Author.Where(a => search == null || a.Name.ToLower().Contains(search.ToLower()) || a.Nationality.ToLower().Contains(search.ToLower())).ToListAsync();

            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(author.Count() / (double)pagingModel.PageSize);


            IEnumerable<Author> items = author.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();

            return items;
        }
        public async Task<Author> GetAuthorById(int id)
        {
            Author author = await _context.Author.Where(m => m.Id == id).FirstOrDefaultAsync();
            return author;
        }
        public async Task AddAuthor(Author author)
        {
            await _context.Author.AddAsync(author);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAuthor(Author author)
        {
            _context.Author.Update(author);
            await _context.SaveChangesAsync();
        }


    }
}
