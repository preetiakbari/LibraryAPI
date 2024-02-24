using System.ComponentModel.DataAnnotations;

namespace LibraryManagementAPIDemo.Models
{
    public class Member : DateClass
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        [EmailAddress(ErrorMessage = "EmailId is not valid")]
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        //public DateTime MembershipStartDate { get; set; }
        //public DateTime? MembershipEndDate { get; set; }
    }
}
