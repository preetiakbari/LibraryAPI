using AutoMapper;
using LibraryManagementAPIDemo.Contexts;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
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
            IEnumerable<Author> author = await _context.Author.Where(a => search == null|| a.Name.ToLower().Contains(search.ToLower()) || a.Nationality.ToLower().Contains(search.ToLower())).ToListAsync();
           
            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(author.Count() / (double)pagingModel.PageSize);

            IEnumerable<Author> items = author.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();

            
            if (!items.Any())
            {
                return null;
            }
            return items;
        }
        public async Task<Author> GetAuthorById(int id)
        {
            Author author = await _context.Author.Where(m => m.Id == id).FirstOrDefaultAsync();
            return author;
        }
        public async Task<String> AddAuthor(Author author)
        {
            await _context.Author.AddAsync(author);
            await _context.SaveChangesAsync();
            return "Author Added Succesfully";
        }
        public async Task<String> UpdateAuthor(Author author)
        {
            _context.Author.Update(author);
            await _context.SaveChangesAsync();
            return "Author Updated Succesfully";
        }
        //public async Task<IEnumerable<Author>> Search(string search)
        //{
        //    IEnumerable<Author> author = await _context.Author
        //        .Where(a => a.Name.ToLower().Contains(search.ToLower()) ||
        //        a.Nationality.ToLower().Contains(search.ToLower())).ToListAsync();

        //    if (!author.Any())
        //    {
        //        return null;
        //    }
        //    return author;
        //}

       
    }
}
