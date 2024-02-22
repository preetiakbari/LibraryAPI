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
        private readonly IMapper _mapper;
        private readonly IPenaltyRepository _penaltyRepository;
        public BorrowingRepository(LibraryContext context, IMapper mapper, IPenaltyRepository penaltyRepository)
        {
            _context = context;
            _mapper = mapper;
            _penaltyRepository = penaltyRepository;
        }
        public async Task<IEnumerable<GetBorrowingDto>> GetBorrowing(DateTime? fromDate, DateTime? toDate, PagingModel pagingModel, string? search)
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
                    IEnumerable<GetBorrowingDto> mapBorrowingFilter = _mapper.Map<IEnumerable<GetBorrowingDto>>(borrowingInRange);
                    return mapBorrowingFilter;
                }
                else if(toDate != null)
                {
                   
                    var borrowingInRange = borrowing.Where(a =>  a.BorrowDate.Date <= toDate).ToList();
                    IEnumerable<GetBorrowingDto> mapBorrowingFilter = _mapper.Map<IEnumerable<GetBorrowingDto>>(borrowingInRange);
                    return mapBorrowingFilter;
                }
                else
                {
                    var borrowingInRange = borrowing.Where(a => a.BorrowDate.Date >= fromDate && a.BorrowDate.Date <= toDate).ToList();
                    IEnumerable<GetBorrowingDto> mapBorrowingFilter = _mapper.Map<IEnumerable<GetBorrowingDto>>(borrowingInRange);
                    return mapBorrowingFilter;
                }
            }
            IEnumerable<GetBorrowingDto> mapBorrowing = _mapper.Map<IEnumerable<GetBorrowingDto>>(items);
            if (!mapBorrowing.Any())
            {
                return null;
            }
            return mapBorrowing;
        }
        public async Task <GetBorrowingDto> GetBorrowingById(int id)
        {
            Borrowing borrowing = _context.Borrowing.Where(b => b.Id == id)
                                .Include(m => m.Member)
                                .Include(b => b.Book).ThenInclude(a => a.Author)
                                .Include(b => b.Book).ThenInclude(b => b.Genre)
                                .FirstOrDefault();
            GetBorrowingDto mapBorrowing = _mapper.Map<GetBorrowingDto>(borrowing);
            return mapBorrowing;
        }
        public async Task<string> AddBorrowing(AddBorrowingDto borrowing)
        {
            var mapBorrowing = _mapper.Map<Borrowing>(borrowing);
            _context.Borrowing.Add(mapBorrowing);
            _context.SaveChanges();
            return "Added SuccessFully";
        }
        public async Task<string> UpdateBorrowing(UpdateBorrowingDto borrowing)
        {
            if (borrowing.IsReturned == true && DateTime.Now > borrowing.ReturnDate)
            {
                AddPenaltyDto addPenaltyDto = new AddPenaltyDto();
                addPenaltyDto.BorrowingId = borrowing.Id;
                addPenaltyDto.Amount = 10;
                addPenaltyDto.IssueDate = DateTime.Now;
                addPenaltyDto.IsPaid = false;
                addPenaltyDto.PaidDate = null;
                _penaltyRepository.AddPenalty(addPenaltyDto);

            }
            var mapBorrowing = _mapper.Map<Borrowing>(borrowing);
            _context.Borrowing.Update(mapBorrowing);
            
            _context.SaveChanges();
            return "Updated SuccessFully";
        }
       
    }
}
