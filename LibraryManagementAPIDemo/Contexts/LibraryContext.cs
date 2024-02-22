using LibraryManagementAPIDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPIDemo.Contexts
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Author> Author { get; set; }
        public DbSet<Book> Book { get; set; }
        public DbSet<Member> Member { get; set; }
        public DbSet<Borrowing> Borrowing { get; set; } 
        public DbSet<Genre> Genre { get; set; }
        public DbSet<Penalty> Penalty { get; set; }
        public DbSet<User> User { get; set; }

       

    }
}
