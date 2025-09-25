using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Books
{
    public class CreateBookRequestDto
    {
        [Required]
        [MaxLength(200, ErrorMessage = "Title cannot be over 200 characters")]
        public string Title { get; set; } = string.Empty;
        [Required]
        [MaxLength(200, ErrorMessage = "Genre cannot be over 200 characters")]
        public string Genre { get; set; } = string.Empty;
        [Required]
        [MaxLength(10, ErrorMessage = "Author cannot be over 10 characters")]
        public string Author { get; set; } = string.Empty;
        [Required]
        [MaxLength(500, ErrorMessage = "Description cannot be over 500 characters")]
        public string description { get; set; } = string.Empty;
        [Required]
        [Range(1,1000)]
        public int TotalCopies { get; set; } = 0;
          [Required]
        [Range(0,1000)]
        public int AvailableCopies { get; set; } = 0;
        
    }
}