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
        private readonly IMapper _mapper;
        public GenreRepository(LibraryContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetGenreDto>> GetGenres(PagingModel pagingModel, string? search)
        {
            IEnumerable<Genre> genre = await _context.Genre
                                        .Where(g => g.Name.ToLower().Contains(search.ToLower())).ToListAsync();
            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(genre.Count() / (double)pagingModel.PageSize);

            IEnumerable<Genre> items = genre.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();

            IEnumerable<GetGenreDto> mapGenre = _mapper.Map<IEnumerable<GetGenreDto>>(items);
            if (!mapGenre.Any())
            {
                return null;
            }
            return mapGenre;
        }
        public async Task<GetGenreDto> GetGenreById(int id)
        {
            Genre genre = _context.Genre.Where(m => m.Id == id).FirstOrDefault();
            GetGenreDto mapGenre = _mapper.Map<GetGenreDto>(genre);
            return mapGenre;
        }
        public async Task<string> AddGenre(AddGenreDto genre)
        {
            var mapGenre = _mapper.Map<Genre>(genre);
            _context.Genre.Add(mapGenre);
            _context.SaveChanges();
            return "Added SuccessFully";
        }
        public async Task<string> UpdateGenre(int id, AddGenreDto genre)
        {
            var mapGenre = _mapper.Map<Genre>(genre);
            mapGenre.Id = id;
            _context.Genre.Update(mapGenre);
            _context.SaveChanges();
            return "Updated SuccessFully";
        }
        public async Task<IEnumerable<GetGenreDto>> Search(string search)
        {
            IEnumerable<Genre> genre = _context.Genre
                .Where(g => g.Name.ToLower().Contains(search.ToLower()));

            IEnumerable<GetGenreDto> mapGenre = _mapper.Map<IEnumerable<GetGenreDto>>(genre);
            if (!mapGenre.Any())
            {
                return null;
            }
            return mapGenre;
        }
    }
}
