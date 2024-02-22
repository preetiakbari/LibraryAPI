using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Dtos.UpdateDtos
{
    public class UpdateBookDto
    {
        public int Id { get; set; }
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public string Title { get; set; }
        public string PublicationYear { get; set; }
        public string ISBN { get; set; }
        public int TotalCopies { get; set; }
        public IFormFile formFile { get; set; }
    }
}
