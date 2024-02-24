namespace LibraryManagementAPIDemo.Models
{
    public class Penalty : DateClass
    {
        public int Id { get; set; }
        public int BorrowingId { get; set; }
        public int Amount { get; set; }
        public DateTime IssueDate { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }
        public Borrowing Borrowing { get; set; }
   
    }
}
