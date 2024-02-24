using AutoMapper;
using LibraryManagementAPIDemo.Contexts;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPIDemo.Repository
{
    public class MemberRepository : IMemberRepository
    {
        private readonly LibraryContext _context;
        public MemberRepository(LibraryContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Member>> GetMembers(PagingModel pagingModel, string? search)
        {
            IEnumerable<Member> member = await _context.Member
                                        .Where(m => search ==  null || m.Name.ToLower().Contains(search.ToLower()) ||
                                        m.Email.ToLower().Contains(search.ToLower()) ||
                                        m.PhoneNumber.ToLower().Contains(search.ToLower())).ToListAsync();

            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(member.Count() / (double)pagingModel.PageSize);

            IEnumerable<Member> items = member.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();
           
            if (!items.Any())
            {
                return null;
            }
            return items;
        }
        public async Task<Member> GetMemberById(int id)
        {
            Member member = _context.Member.Where(m => m.Id == id).FirstOrDefault();
            return member;
        }
        public async Task<string> AddMember(Member member)
        {
            await _context.Member.AddAsync(member);
            await _context.SaveChangesAsync();
            return "Added SuccessFully";
        }
        public async Task<string> UpdateMember(Member member)
        {
            _context.Member.Update(member);
            await _context.SaveChangesAsync();
            return "Updated SuccessFully";
        }
       

    }
}
