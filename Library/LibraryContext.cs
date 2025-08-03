using Library.Models;
using Microsoft.EntityFrameworkCore;

namespace Library
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(
            DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .Property(b => b.Id)
                .ValueGeneratedNever();

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.Author);

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.YearPublished);

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.Title);

            base.OnModelCreating(modelBuilder);
        }
    }
}
