using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.ViewModels;

namespace LibraryManagementSystem.Models
{
    public class Categories 
    {
        public Guid Id { get; set; }

        [Column("categoryName")]
        public string CategoryName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public string Status { get; set; } = "Active";

        public override string ToString()
        {
            return "Id > " + Id + "\nCategory Name > " + CategoryName + "\nCreated At > " + CreatedAt + "\nStatus > " + Status;
        }
    }
}
