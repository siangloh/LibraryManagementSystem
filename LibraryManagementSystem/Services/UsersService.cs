using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    internal class UsersService
    {
        private readonly LibraryDbContext _context;
        public UsersService(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Users> GetAllUsers() => _context.Users.ToList();
        
        public bool IsUserExist(Guid id)
        {
            if (id == Guid.Empty) return false;
            return _context.Users.Any(u => u.Id == id);
        }

        public bool IsUsernameTaken(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }

        public bool IsEmailTaken(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }
    }
}
