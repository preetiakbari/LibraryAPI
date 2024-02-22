using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Dtos.GetDtos
{
    public class GetBorrowingDto
    {
        public int Id { get; set; }
        public Book Book { get; set; }
        public Member Member { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }
    }
}
