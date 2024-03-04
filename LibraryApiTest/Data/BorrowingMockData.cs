using LibraryManagementAPIDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApiTest.Data
{
    internal class BorrowingMockData
    {
        public static async Task<List<Borrowing>> GetBorrowings()
        {
            List<Borrowing> borrowing = new List<Borrowing>()
            {
                new Borrowing()
                {
                    Id = 1,
                    Book = new Book()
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
                    },
                    Member = new Member()
                    {
                         Id = 1,
                        Name = "Preeti Akbari",
                        Address = "23, Main Street",
                        Email = "preeti92@gmail.com",
                        PhoneNumber = "4563319"
                    },
                    BorrowDate = DateTime.Now,
                    ReturnDate = new DateTime(2024-11-20),
                    IsReturned = false


                }
            };

            return borrowing;
        }
    }
}
