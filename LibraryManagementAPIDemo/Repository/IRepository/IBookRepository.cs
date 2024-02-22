using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetBooks(PagingModel pagingModel, string? search);
        Task<Book> GetBookById(int id);
        Task<string> AddBook(AddBookDto book);
        Task<string> UpdateBook(UpdateBookDto book);
    }
}
