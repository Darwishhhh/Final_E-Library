using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Identity.Client;
using Microsoft.Net.Http.Headers;

namespace api.Dtos.Borrows
{
    public class BorrowedBooksDto
    {
        public int? BookID { get; set; } 
        public string Genre { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public int TotalCopies { get; set; } = 100;
        public int AvailableCopies { get; set; } = 100;
        public DateTime BorrowedAt { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);
        public DateTime? ReturnDate { get; set; }
    }
}