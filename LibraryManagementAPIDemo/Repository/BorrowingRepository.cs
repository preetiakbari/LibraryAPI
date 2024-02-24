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
    public class BorrowingRepository : IBorrowingRepository
    {
        private readonly LibraryContext _context;
        private readonly IPenaltyRepository _penaltyRepository;
        public BorrowingRepository(LibraryContext context,IPenaltyRepository penaltyRepository)
        {
            _context = context;
            _penaltyRepository = penaltyRepository;
        }
        public async Task<IEnumerable<Borrowing>> GetBorrowing(DateTime? fromDate, DateTime? toDate, PagingModel pagingModel, string? search)
        {
            IEnumerable<Borrowing> borrowing = await _context.Borrowing
                                        .Include(m => m.Member)
                                        .Include(b => b.Book).ThenInclude(a => a.Author)
                                        .Include(b => b.Book).ThenInclude(b => b.Genre)
                                        .Where(g => search == null || g.Member.Name.ToLower().Contains(search.ToLower()))
                                        .ToListAsync();
          
            int CurrentPage = pagingModel.PageNumber > 1 ? pagingModel.PageNumber : 1;
            int TotalPages = (int)Math.Ceiling(borrowing.Count() / (double)pagingModel.PageSize);
            IEnumerable<Borrowing> items = borrowing
                                             .Skip((CurrentPage - 1) * pagingModel.PageSize)
                                             .Take(pagingModel.PageSize)
                                             .ToList();
            
            if (fromDate != null || toDate != null)
            {
               
                if(fromDate != null)
                {
                   
                    var borrowingInRange = borrowing.Where(a => a.BorrowDate.Date >= fromDate).ToList();
                    return borrowingInRange;
                }
                else if(toDate != null)
                {
                   
                    var borrowingInRange = borrowing.Where(a =>  a.BorrowDate.Date <= toDate).ToList();
                    return borrowingInRange;
                }
                else
                {
                    var borrowingInRange = borrowing.Where(a => a.BorrowDate.Date >= fromDate && a.BorrowDate.Date <= toDate).ToList();
                    return borrowingInRange;
                }
            }
            if (!items.Any())
            {
                return null;
            }
            return items;
        }
        public async Task<Borrowing> GetBorrowingById(int id)
        {
            Borrowing borrowing = _context.Borrowing.Where(b => b.Id == id)
                                .Include(m => m.Member)
                                .Include(b => b.Book).ThenInclude(a => a.Author)
                                .Include(b => b.Book).ThenInclude(b => b.Genre)
                                .FirstOrDefault();
            return borrowing;
        }
        public async Task<string> AddBorrowing(Borrowing borrowing)
        {
            await _context.Borrowing.AddAsync(borrowing);
            await _context.SaveChangesAsync();
            return "Added SuccessFully";
        }
        public async Task<string> UpdateBorrowing(Borrowing borrowing)
        {
            if (borrowing.IsReturned == true && DateTime.Now > borrowing.ReturnDate)
            {
                Penalty addPenalty = new Penalty();
                addPenalty.BorrowingId = borrowing.Id;
                addPenalty.Amount = 10;
                addPenalty.IssueDate = DateTime.Now;
                addPenalty.IsPaid = false;
                addPenalty.PaidDate = null;
                _penaltyRepository.AddPenalty(addPenalty);

            }
            _context.Borrowing.Update(borrowing);
            await _context.SaveChangesAsync();
            return "Updated SuccessFully";
        }
       
    }
}
