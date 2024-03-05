using LibraryManagementAPIDemo.Dtos.UpdateDtos;

namespace LibraryManagementAPIDemo.Models
{
    public class Author : DateClass
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Nationality { get; set; }

        public void UpdateAuthor(string? firstName, string? lastName, string? nationality)
        {
            Name = firstName + " " + lastName;
            Nationality = nationality;
        }
    }
}

