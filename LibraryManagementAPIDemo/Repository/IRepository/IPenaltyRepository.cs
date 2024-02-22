using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IPenaltyRepository
    {
        Task<IEnumerable<Penalty>> GetPenalty(PagingModel pagingModel, string? search);
        Task<Penalty> GetPenaltyById(int id);
        Task<string> AddPenalty(Penalty penalty);
        Task<string> UpdatePenalty(Penalty penalty);
       
    }
}
