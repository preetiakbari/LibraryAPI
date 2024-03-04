namespace LibraryManagementAPIDemo.Models
{
    public class Book : DateClass
    {
        public int Id { get; set; }
        public int AuthorId { get; set; }   
        public int GenreId { get; set; }
        public string Title { get; set; }
        public string PublicationYear { get; set; }
        public string ISBN { get; set; }
        public int TotalCopies { get; set; }
        public string BookImage { get; set; }
        public string AvailableBook { get; set; }
        public Author Author { get; set; }
        public Genre Genre { get; set; }
    }
}
