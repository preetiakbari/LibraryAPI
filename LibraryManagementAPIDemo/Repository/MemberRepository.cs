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
        private readonly IMapper _mapper;
        public MemberRepository(LibraryContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetMemberDto>> GetMembers(PagingModel pagingModel)
        {
            IEnumerable<Member> member = await _context.Member.ToListAsync();
            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(member.Count() / (double)pagingModel.PageSize);

            IEnumerable<Member> items = member.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();
            IEnumerable<GetMemberDto> mapMember = _mapper.Map<IEnumerable<GetMemberDto>>(items);
            if (!mapMember.Any())
            {
                return null;
            }
            return mapMember;
        }
        public async Task<GetMemberDto> GetMemberById(int id)
        {
            Member member = _context.Member.Where(m => m.Id == id).FirstOrDefault();
            GetMemberDto mapMember = _mapper.Map<GetMemberDto>(member);
            return mapMember;
        }
        public async Task<string> AddMember(AddMemberDto member)
        {
            var mapMember = _mapper.Map<Member>(member);
            mapMember.Name = member.FirstName+ " " + member.LastName;
            _context.Member.Add(mapMember);
            _context.SaveChanges();
            return "Added SuccessFully";
        }
        public async Task<string> UpdateMember(UpdateMemberDto member)
        {
            var mapMember = _mapper.Map<Member>(member);
            mapMember.Name = member.FirstName+ " " + member.LastName;
            _context.Member.Update(mapMember);
            _context.SaveChanges();
            return "Updated SuccessFully";
        }
        public async Task<IEnumerable<GetMemberDto>> Search(string search)
        {
            IEnumerable<Member> members = _context.Member
                .Where(m => m.Name.ToLower().Contains(search.ToLower()) ||
                m.Email.ToLower().Contains(search.ToLower()) ||
                m.PhoneNumber.ToLower().Contains(search.ToLower()));
                
            IEnumerable<GetMemberDto> mapMember = _mapper.Map<IEnumerable<GetMemberDto>>(members);
            if (!mapMember.Any())
            {
                return null;
            }
            return mapMember;
        }

    }
}
