using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Dtos.GetDtos
{
    public class GetPenaltyDto
    {
        public int Id { get; set; }
        public Borrowing Borrowing { get; set; }
        //public int MemberId { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssueDate { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }
        
    }
}
