// using LibraryManagementSystem.Models;
// using Microsoft.EntityFrameworkCore;

// namespace LibraryManagementSystem.Data
// {
//     public class AppDbContext : DbContext
//     {
//         public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

//         public DbSet<User> Users => Set<User>();

//         protected override void OnModelCreating(ModelBuilder modelBuilder)
//         {
//             base.OnModelCreating(modelBuilder);
//             modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
//         }
//     }
// }





using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Users table
        public DbSet<User> Users { get; set; } = null!;

        // Books table
        public DbSet<Book> Books { get; set; } = null!;

        // BookIssues table
        public DbSet<BookIssue> BookIssues { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique index on Username
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Optional: Unique index for bookName + author combination
            modelBuilder.Entity<Book>()
                .HasIndex(b => new { b.BookName, b.Author })
                .IsUnique();

            
        }
    }
}
