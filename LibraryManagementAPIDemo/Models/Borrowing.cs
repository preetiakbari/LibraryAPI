namespace LibraryManagementAPIDemo.Models
{
    public class Borrowing : DateClass
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public Member Member { get; set; }
        public Book Book { get; set; }
        public bool IsReturned { get; set; } = false;
    }
}
