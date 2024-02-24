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
    public class GenreRepository : IGenreRepository
    {
        private readonly LibraryContext _context;
        public GenreRepository(LibraryContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Genre>> GetGenres(PagingModel pagingModel, string? search)
        {
            IEnumerable<Genre> genre = await _context.Genre
                                        .Where(g => search == null || g.Name.ToLower().Contains(search.ToLower())).ToListAsync();
            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(genre.Count() / (double)pagingModel.PageSize);

            IEnumerable<Genre> items = genre.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();

            if (!items.Any())
            {
                return null;
            }
            return items;
        }
        public async Task<Genre> GetGenreById(int id)
        {
            Genre genre = _context.Genre.Where(m => m.Id == id).FirstOrDefault();
            return genre;
        }
        public async Task<string> AddGenre(Genre genre)
        {
            await _context.Genre.AddAsync(genre);
            await _context.SaveChangesAsync();
            return "Added SuccessFully";
        }
        public async Task<string> UpdateGenre(Genre genre)
        {
            _context.Genre.Update(genre);
            await _context.SaveChangesAsync();
            return "Updated SuccessFully";
        }
      
    }
}
