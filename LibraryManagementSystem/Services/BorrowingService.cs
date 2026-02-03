using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services
{
    internal class BorrowingService
    {
        private readonly LibraryDbContext _context;
        public BorrowingService(LibraryDbContext context) { _context = context; }

        public async Task<List<BorrowRecords>> GetAllRecords()
        {
            return await _context.BorrowRecords
                                 .Include(br => br.Book)
                                 .Include(br => br.User)
                                 .ToListAsync();
        }

        public void UpdateRecord(BorrowRecords record) { _context.Update(record); _context.SaveChanges(); }
        public void DeleteRecord(BorrowRecords record) { _context.Remove(record); _context.SaveChanges(); }

        public bool AddBorrowing(BorrowRecords newRecord)
        {
            if (newRecord == null)
            {
                Debug.WriteLine(nameof(newRecord));
                return false;
            }
            try
            {
                _context.BorrowRecords.Add(newRecord);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> HasUnreturnedBooks(Guid userId)
        {
            return await _context.BorrowRecords
                .AnyAsync(b => b.User.Id == userId && b.Status == "Borrowed");
        }
    }
}
