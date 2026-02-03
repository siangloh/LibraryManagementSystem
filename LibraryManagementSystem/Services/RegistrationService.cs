using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    internal class RegistrationService
    {
        private readonly LibraryDbContext _context = new LibraryDbContext();

        public string RegisterUser(Users user)
        {
            try
            {
                if (user == null) throw new Exception(nameof(user));
                
                _context.Users.Add(user);
                _context.SaveChanges();
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating user: " + ex.Message);
            }
        }

     

    }
}
