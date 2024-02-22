using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IAuthorRepository
    {
        Task<IEnumerable<Author>> GetAuthors(PagingModel pagingModel,string? search);
        Task<Author> GetAuthorById(int id);
        Task<String> AddAuthor(Author author);
        Task<String> UpdateAuthor(Author author);
        //Task<IEnumerable<Author>> Search(string search);
    }
}
