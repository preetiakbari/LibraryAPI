using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPIDemo.Models;

namespace LibraryApiTest.Data
{
    public class MemberData
    {
        public static async Task<IEnumerable<Member>> GetAllMember()
        {
            IEnumerable<Member> member = new List<Member>()
            {
                new Member()
                {
                    Id = 1,
                    Name = "Preeti Akbari",
                    Address = "23, Main Street",
                    Email = "preeti92@gmail.com",
                    PhoneNumber = "4563319"

                }
            };

            return member;
        }
        
    }
}
