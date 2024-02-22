using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Dtos.AddDtos
{
    public class AddBorrowingDto
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
