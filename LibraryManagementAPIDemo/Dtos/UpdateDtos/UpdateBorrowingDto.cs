using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Dtos.UpdateDtos
{
    public class UpdateBorrowingDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }
    }
}
