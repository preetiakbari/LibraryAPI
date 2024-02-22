using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IBorrowingRepository
    {
        Task<IEnumerable<Borrowing>> GetBorrowing(DateTime? fromDate, DateTime? toDate,PagingModel pagingModel, string? search);
        Task<Borrowing> GetBorrowingById(int id);
        Task<string> AddBorrowing(Borrowing borrowing);
        Task<string> UpdateBorrowing(Borrowing borrowing);
    }
}
