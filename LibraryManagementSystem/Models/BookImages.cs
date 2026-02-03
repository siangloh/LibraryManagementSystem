using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    [Table("BookImages")]
    public class BookImages
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        [Column("bookId")]
        public Guid BookId { get; set; }

        [ForeignKey("BookId")]
        public virtual Books book { get; set; }
        public string path { get; set; }
    }
}
