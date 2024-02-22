using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Dtos.AddDtos
{
    public class AddPenaltyDto
    {
        public int BorrowingId { get; set; }
        //public int MemberId { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssueDate { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }

    }
}
