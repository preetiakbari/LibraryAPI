using LibraryManagementAPIDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApiTest.Data
{
    public class AuthorMockData
    {
        public static async Task<List<Author>> GetAllAuthor()
        {
            List<Author> author = new List<Author>()
            {
                new Author()
                {
                    Id = 1,
                    Name = "Ram Das",
                    Nationality = "Indian"
                },
                new Author()
                {
                    Id = 2,
                    Name = "John Rey",
                    Nationality = "American"
                }

            };
            return author;
        }
        public static async Task<List<Author>> GetEmptyAuthor()
        {
            List<Author> author = new List<Author>();
            return author;
        }
    }
}
