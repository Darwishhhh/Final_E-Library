using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Reviews
{
    public class CreateReviewsDto
    {
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [MaxLength(280, ErrorMessage = "Comment cannot be over 280 characters")]
        [MinLength(5, ErrorMessage = "Comment must be atleast 5 characters")]

       public string Comments { get; set; } = string.Empty;
    }
}