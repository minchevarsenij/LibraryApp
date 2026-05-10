using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;

namespace LibraryApp.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options) { }

        // ── DbSets (= tables) ──────────────────────────────────────────
        public DbSet<Book>   Books   { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan>   Loans   { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Relationships (Fluent API) ─────────────────────────────

            // Book → Loans  (one-to-many, cascade delete)
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            // Member → Loans  (one-to-many, cascade delete)
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Column constraints ─────────────────────────────────────
            modelBuilder.Entity<Book>(entity =>
            {
                entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
                entity.Property(b => b.Author).IsRequired().HasMaxLength(100);
                entity.Property(b => b.ISBN).HasMaxLength(20);
            });

            modelBuilder.Entity<Member>(entity =>
            {
                entity.Property(m => m.FullName).IsRequired().HasMaxLength(150);
                entity.Property(m => m.Email).IsRequired().HasMaxLength(200);
                entity.HasIndex(m => m.Email).IsUnique();   // unique e-mails
                entity.Property(m => m.PhoneNumber).HasMaxLength(20);
            });

            // ── Seed data ──────────────────────────────────────────────
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Война и мир",         Author = "Лев Толстой",          ISBN = "978-954-756-101-1", YearPublished = 1869 },
                new Book { Id = 2, Title = "1984",                Author = "Джордж Оруел",          ISBN = "978-954-756-202-2", YearPublished = 1949 },
                new Book { Id = 3, Title = "Малкият принц",       Author = "Антоан дьо Сент-Екзюпери", ISBN = "978-954-756-303-3", YearPublished = 1943 }
            );

            modelBuilder.Entity<Member>().HasData(
                new Member { Id = 1, FullName = "Иван Петров",   Email = "ivan@example.com",  PhoneNumber = "0888-111-222" },
                new Member { Id = 2, FullName = "Мария Георгиева", Email = "maria@example.com", PhoneNumber = "0877-333-444" }
            );

            modelBuilder.Entity<Loan>().HasData(
                new Loan { Id = 1, BookId = 1, MemberId = 1, LoanDate = new DateTime(2024, 3, 1),  ReturnDate = new DateTime(2024, 3, 15) },
                new Loan { Id = 2, BookId = 2, MemberId = 2, LoanDate = new DateTime(2024, 4, 10), ReturnDate = null }   // not yet returned
            );
        }
    }
}
