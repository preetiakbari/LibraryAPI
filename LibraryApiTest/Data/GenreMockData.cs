using LibraryManagementAPIDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApiTest.Data
{
    public class GenreMockData
    {
        public static async Task<List<Genre>> GetAllGenre()
        {
            List<Genre> genre = new List<Genre>()
            {
                new Genre()
                {
                    Id = 1,
                    Name = "Educational"
                }

            };
            return genre;
        }
    }
}
