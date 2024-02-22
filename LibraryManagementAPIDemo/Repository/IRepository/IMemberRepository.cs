using System.Threading.Tasks;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetMembers(PagingModel pagingModel, string? search);
        Task<Member> GetMemberById(int id);
        Task<string> AddMember(Member member);
        Task<string> UpdateMember(Member member);
    }
}
