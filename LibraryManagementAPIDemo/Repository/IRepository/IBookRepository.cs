using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IBookRepository
    {
        Task<IEnumerable<GetBookDto>> GetBooks(PagingModel pagingModel, string? search);
        Task<GetBookDto> GetBookById(int id);
        Task<string> AddBook(AddBookDto book);
        Task<string> UpdateBook(UpdateBookDto book);
        //Task<IEnumerable<GetBookDto>> Search(string search);
    }
}
