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
        public PenaltyRepository(LibraryContext context)
        {
            _context = context;
        }
        public async Task<IList<Penalty>> GetPenalty(PagingModel pagingModel, string? search)
        {
            IList<Penalty> penalty = await _context.Penalty
                                            .Include(b => b.Borrowing).ThenInclude(m => m.Member)
                                            .Include(b => b.Borrowing).ThenInclude(b => b.Book)
                                            .Include(b => b.Borrowing).ThenInclude(b => b.Book).ThenInclude(g => g.Genre)
                                            .Include(b => b.Borrowing).ThenInclude(b => b.Book).ThenInclude(g => g.Author)
                                            .Where(p => search == null || p.IssueDate.ToString() == search)
                                            .ToListAsync();

            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(penalty.Count() / (double)pagingModel.PageSize);

            IList<Penalty> items = penalty.Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();
            
            return items;
        }
        public async Task<Penalty> GetPenaltyById(int id)
        {
            Penalty penalty = _context.Penalty.Where(m => m.Id == id)
                                .Include(b => b.Borrowing).ThenInclude(m => m.Member)
                                .Include(b => b.Borrowing).ThenInclude(b => b.Book)
                                .Include(b => b.Borrowing).ThenInclude(b => b.Book).ThenInclude(g => g.Genre)
                                .Include(b => b.Borrowing).ThenInclude(b => b.Book).ThenInclude(g => g.Author).FirstOrDefault();
            
            return penalty;
        }
        public async Task AddPenalty(Penalty penalty)
        {
            await _context.Penalty.AddAsync(penalty);
            await _context.SaveChangesAsync();
        }
        public async Task UpdatePenalty(Penalty penalty)
        {
            _context.Penalty.Update(penalty);
           await _context.SaveChangesAsync();
        }
       
    }
}
