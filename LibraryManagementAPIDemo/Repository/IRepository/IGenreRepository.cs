using System.Threading.Tasks;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IGenreRepository
    {
        Task<IEnumerable<GetGenreDto>> GetGenres(PagingModel pagingModel, string? search);
        Task<GetGenreDto> GetGenreById(int id);
        Task<string> AddGenre(AddGenreDto genre);
        Task<string> UpdateGenre(int id, AddGenreDto genre);
        Task<IEnumerable<GetGenreDto>> Search(string search);
    }
}
