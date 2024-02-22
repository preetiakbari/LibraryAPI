using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Repository.IRepository
{
    public interface IAuthenticationRepository
    {
        Task<int> AddUser(User user);
        IEnumerable<User> GetUsers();
        //string CreateToken(User user);
        //void CreateHashPassword(string password, out byte[] passwordSalt, out byte[] passwordHash);
        //bool VerifyPassword(string password, byte[] passwordSalt, byte[] passwordHash);
    }
}
