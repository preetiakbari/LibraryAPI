using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IPenaltyRepository
    {
        Task<IEnumerable<GetPenaltyDto>> GetPenalty(PagingModel pagingModel);
        Task<GetPenaltyDto> GetPenaltyById(int id);
        Task<string> AddPenalty(AddPenaltyDto penalty);
        Task<string> UpdatePenalty(UpdatePenaltyDto penalty);
       
    }
}
