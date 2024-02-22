using System.Threading.Tasks;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IGenreRepository
    {
        Task<IEnumerable<Genre>> GetGenres(PagingModel pagingModel, string? search);
        Task<Genre> GetGenreById(int id);
        Task<string> AddGenre(Genre genre);
        Task<string> UpdateGenre(Genre genre);
    }
}
