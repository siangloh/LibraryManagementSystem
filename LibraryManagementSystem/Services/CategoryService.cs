using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Helpers;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services
{
    internal class CategoryService
    {
        private readonly LibraryDbContext _context;
        public CategoryService(LibraryDbContext context)
        {
            _context = context;
        }
        
        public async Task<List<Categories>> GetAllCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        public bool IsCategoryExists(Guid categoryId)
        {
            return _context.Categories.Any(c => c.Id == categoryId);
        }

    }
}
