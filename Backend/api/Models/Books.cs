using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    [Table("Books")]
    public class Books
    {

        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public int TotalCopies { get; set; } = 100;
        public int AvailableCopies { get; set; } = 100;
        public List<Reviews> Review { get; set; } = new List<Reviews>();
        public List<Borrows> Borrow { get; set; } = new List<Borrows>();
    }
}