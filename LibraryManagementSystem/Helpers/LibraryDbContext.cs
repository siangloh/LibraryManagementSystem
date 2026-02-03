using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Helpers
{
    public class LibraryDbContext :DbContext
    {
        public LibraryDbContext() { }
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        // based on the database
        public DbSet<Users> Users { get; set; } 
        public DbSet<Books> Books { get; set; } 
        public DbSet<Categories> Categories { get; set; } 
        public DbSet<BorrowRecords> BorrowRecords { get; set; }
        public DbSet<BookImages> BookImages{ get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=LAPTOP-JB60VQHB\\SQLEXPRESS;Initial Catalog=LibraryManagementSystem;Integrated Security=True;Connect Timeout=30;");
            }
        }
    }
}
