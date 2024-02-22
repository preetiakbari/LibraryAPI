using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IBorrowingRepository
    {
        Task<IEnumerable<GetBorrowingDto>> GetBorrowing(DateTime? fromDate, DateTime? toDate,PagingModel pagingModel, string? search);
        Task<GetBorrowingDto> GetBorrowingById(int id);
        Task<string> AddBorrowing(AddBorrowingDto borrowing);
        Task<string> UpdateBorrowing(UpdateBorrowingDto borrowing);
    }
}
