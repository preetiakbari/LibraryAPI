using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementAPIDemo.Models;

namespace LibraryApiTest.Data
{
    public class MemberMockData
    {
        public static async Task<List<Member>> GetAllMember()
        {
            List<Member> member = new List<Member>()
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

        public static async Task<List<Member>> GetEmptyMember()
        {
            List<Member> member = new List<Member>();
            return member;
        }

    }
}
