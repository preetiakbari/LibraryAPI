using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Dtos.GetDtos
{
    public class GetBookDto
    {
        public int Id { get; set; }
        public Author Author { get; set; }
        public Genre Genre { get; set; }
        public string Title { get; set; }
        public string PublicationYear { get; set; }
        public string ISBN { get; set; }
        public int TotalCopies { get; set; }
        public string BookImage { get; set; }
        public string AvailableBook {  get; set; }
    }
}
