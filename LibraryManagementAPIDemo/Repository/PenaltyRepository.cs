using AutoMapper;
using AutoMapper.Execution;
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
    public class PenaltyRepository : IPenaltyRepository
    {
        private readonly LibraryContext _context;
        private readonly IMapper _mapper;
        public PenaltyRepository(LibraryContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetPenaltyDto>> GetPenalty(PagingModel pagingModel)
        {
            IEnumerable<Penalty> penalty = await _context.Penalty
                                            .Include(b => b.Borrowing).ThenInclude(m => m.Member)
                                            .Include(b => b.Borrowing).ThenInclude(b => b.Book)
                                            .Include(b => b.Borrowing).ThenInclude(b => b.Book).ThenInclude(g => g.Genre)
                                            .Include(b => b.Borrowing).ThenInclude(b => b.Book).ThenInclude(g => g.Author).ToListAsync();

            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(penalty.Count() / (double)pagingModel.PageSize);

            IEnumerable<Penalty> items = penalty.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();
            IEnumerable<GetPenaltyDto> map = _mapper.Map<IEnumerable<GetPenaltyDto>>(items);
            if (!map.Any())
            {
                return null;
            }
            return map;
        }
        public async Task<GetPenaltyDto> GetPenaltyById(int id)
        {
            Penalty penalty = _context.Penalty.Where(m => m.Id == id)
                                .Include(b => b.Borrowing).ThenInclude(m => m.Member)
                                .Include(b => b.Borrowing).ThenInclude(b => b.Book)
                                .Include(b => b.Borrowing).ThenInclude(b => b.Book).ThenInclude(g => g.Genre)
                                .Include(b => b.Borrowing).ThenInclude(b => b.Book).ThenInclude(g => g.Author).FirstOrDefault();
            GetPenaltyDto map = _mapper.Map<GetPenaltyDto>(penalty);
            return map;
        }
        public async Task<string> AddPenalty(AddPenaltyDto penalty)
        {
            var map = _mapper.Map<Penalty>(penalty);
            _context.Penalty.Add(map);
            _context.SaveChanges();
            return "Added SuccessFully";
        }
        public async Task<string> UpdatePenalty(UpdatePenaltyDto penalty)
        {
            var map = _mapper.Map<Penalty>(penalty);
            _context.Penalty.Update(map);
            _context.SaveChanges();
            return "Updated SuccessFully";
        }
       
    }
}
