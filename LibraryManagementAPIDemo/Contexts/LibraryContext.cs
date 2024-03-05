using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Serilog.Context;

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

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is DateClass && (
                        e.State == EntityState.Added
                        || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                ((DateClass)entityEntry.Entity).UpdatedDate = DateTime.Now;

                if (entityEntry.State == EntityState.Added)
                {
                    ((DateClass)entityEntry.Entity).CreatedDate = DateTime.Now;
                }
            }

            //foreach (var entry in entries)
            //{
            //    var entityType = entry.Entity.GetType().Name;
            //    //var beforeObject = entry.State == EntityState.Modified ? JsonConvert.SerializeObject(entry.OriginalValues.ToObject()) : null;
            //    var afterObject = JsonConvert.SerializeObject(entry.CurrentValues.ToObject());

            //    //LogContext.PushProperty("BeforeObject",beforeObject);
            //    LogContext.PushProperty("AfterObject", afterObject);

            //}
            return await base.SaveChangesAsync();
        }
    }
}
