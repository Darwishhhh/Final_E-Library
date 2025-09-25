using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Reviews;
using api.Models;

namespace api.Dtos.Books
{
    public class BooksDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public int TotalCopies { get; set; } = 0;
        public int AvailableCopies { get; set; } = 0;
        public List<ReviewsDto> Review { get; set; }
    }
}