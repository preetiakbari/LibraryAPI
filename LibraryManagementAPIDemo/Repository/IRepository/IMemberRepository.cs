using System.Threading.Tasks;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IMemberRepository
    {
        Task<IEnumerable<GetMemberDto>> GetMembers(PagingModel pagingModel);
        Task<GetMemberDto> GetMemberById(int id);
        Task<string> AddMember(AddMemberDto member);
        Task<string> UpdateMember(UpdateMemberDto member);
        Task<IEnumerable<GetMemberDto>> Search(string search);
    }
}
