using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    internal class LoginService
    {
        private readonly LibraryDbContext _context = new LibraryDbContext();
        public bool Authenticate(string username, SecureString password)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Username == username);
                if (user == null) return false;
                return HashingHelper.VerifyPassword(password, user.Password);
            }
            catch
            {
                return false;
            }
        }

        public Users GetUserByUsername(string username)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return null; else return user;
        }
    }
}
