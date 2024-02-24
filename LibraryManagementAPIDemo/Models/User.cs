namespace LibraryManagementAPIDemo.Models
{
    public class User : DateClass
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public string role { get; set; }
    }
}
