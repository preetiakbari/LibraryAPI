using LibraryManagementAPIDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApiTest.Data
{
    public class BookMockData
    {
        public static async Task<List<Book>> GetBooks()
        {
            List<Book> book = new List<Book>()
            {
                new Book()
                {
                    Id = 1,
                    Title = "Asp.Net Core",
                    PublicationYear = "2011",
                    ISBN = "3598956",
                    TotalCopies = 10,
                    BookImage = "C:\\Users\\om\\source\\repos\\LibraryAPI\\LibraryManagementAPIDemo\\uploads\\Screenshot (45).png",
                    AvailableBook = "10",
                    Author = new Author()
                    {
                        Id=1,
                        Name = "Ram Das",
                        Nationality = "Indian"
                    },
                    Genre = new Genre()
                    {
                        Id = 1,
                        Name = "Educational"
                    }
                }
            };

            return book;
        }
    }
}
