using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services
{
    internal class BooksService
    {
        private readonly LibraryDbContext _context;

        public BooksService(LibraryDbContext context)
        {
            _context = context;
        }

        public bool AddBook(Books newBook)
        {
            if (newBook == null)
            {
                Debug.WriteLine(nameof(newBook));
                return false;
            }
            try
            {
                _context.Books.Add(newBook);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        public async Task<List<Books>> GetBookList()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task<List<Books>> GetBookListWithCtgName()
        {
            return await _context.Books.Include(b => b.Category).ToListAsync();
        }

        public Books GetBookById(Guid id)
        {
            try
            {
                Books book = _context.Books.Find(id);
                return book;
            }
            catch
            {
                return null;
            }
        }

        public async Task UpdateBook(Books book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateBookStatus(Guid id, string newStatus)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return false;

            book.Status = newStatus;
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return true;
        }

        public List<Books> GetAllBooks()
        {
            return _context.Books.ToList();
        }

        public async Task<bool> AddStock(Guid id)
        {
            try
            {
                var book = GetBookById(id);
                if (book == null) return false;

                book.StockQty += 1;
                await UpdateBook(book);

                return true;
            }
            catch (Exception ex)
            {
                Debug.Write("Errror: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> DeductStock(Guid id)
        {
            try
            {
                var book = GetBookById(id);
                if (book == null) return false;

                book.StockQty -= 1;
                await UpdateBook(book);

                return true;
            }
            catch (Exception ex)
            {
                Debug.Write("Errror: " + ex.Message);
                return false;
            }
        }

        public bool IsBookExist(Guid id)
        {
            if (id == Guid.Empty) return false;
            return _context.Books.Any(b => b.Id == id);
        }

        public bool IsBookNameExist (string name)
        {
            if (name == null) return false;
            return _context.Books.Any(b => b.BookName == name);
        }

        public List<Books> GetAllBooksWithActive()
        {
            return _context.Books.Where(b => b.Status == "Active").ToList();
        }       
    }
}
