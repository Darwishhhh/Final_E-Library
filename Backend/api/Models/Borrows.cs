using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    [Table("Borrows")]
    public class Borrows
    {
        public string? UsersId { get; set; }
        public int? BookID { get; set; }
        public Users? Users { get; set; }
        public Books? Books { get; set; }
        public DateTime BorrowedAt { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);
        public DateTime? ReturnDate { get; set; }
        
    }
}