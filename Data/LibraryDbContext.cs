using Microsoft.EntityFrameworkCore;
using LibraryManagementApp.Models;
using Microsoft.Extensions.Configuration;
using System.IO;
using System;

namespace LibraryManagementApp.Data
{
    public class LibraryDbContext : DbContext
    {
        // Constructor mặc định - dùng trong production (SQL Server)
        public LibraryDbContext() { }

        // Constructor cho Unit Test - nhận options từ bên ngoài (InMemory DB)
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<BorrowTicket> BorrowTickets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Chỉ cấu hình SQL Server nếu chưa được cấu hình từ bên ngoài (ví dụ: InMemory trong test)
            if (!optionsBuilder.IsConfigured)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình quan hệ Book <-> BorrowTicket
            modelBuilder.Entity<BorrowTicket>()
                .HasOne(bt => bt.Book)
                .WithMany(b => b.BorrowTickets)
                .HasForeignKey(bt => bt.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình quan hệ Member <-> BorrowTicket
            modelBuilder.Entity<BorrowTicket>()
                .HasOne(bt => bt.Member)
                .WithMany(m => m.BorrowTickets)
                .HasForeignKey(bt => bt.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data mẫu
            modelBuilder.Entity<Member>().HasData(
                new Member { Id = 1, Name = "Nguyễn Văn A", StudentCode = "SV001" },
                new Member { Id = 2, Name = "Trần Thị B", StudentCode = "SV002" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Lập trình C# cơ bản", Author = "Nguyễn Văn Tèo", Category = "CNTT", IsAvailable = true },
                new Book { Id = 2, Title = "Kinh tế vi mô", Author = "Trần Thị Lan", Category = "Kinh Tế", IsAvailable = true },
                new Book { Id = 3, Title = "Toán cao cấp", Author = "Lê Văn Minh", Category = "Toán học", IsAvailable = true }
            );
        }
    }
}
