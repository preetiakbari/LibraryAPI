using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPIDemo.Models;

namespace LibraryApiTest.Data
{
    public class PenaltyMockData
    {
        public static async Task<IList<Penalty>> GetAllPenalty()
        {
            IList<Penalty> penalty = new List<Penalty>()
            {
                new Penalty()
                {
                    Id = 1,
                    Borrowing = new Borrowing()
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
                        BorrowDate = new DateTime(2023-11-20),
                        ReturnDate = new DateTime(2023-12-20),
                        IsReturned = false
                    },
                    Amount = 10,
                    IssueDate = DateTime.Now,
                    IsPaid = true,
                    PaidDate = DateTime.Now,
                }
            };

            return penalty;
        }
    }
}
