using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Reviews
{
    public class UpdateReviewRequestDto
    {
          [Required]
          [Range(1,5)]
         public int Rating {get;set;}
         [Required]
        [MinLength(5, ErrorMessage = "Comment must be atleast 5 characters")]
        [MaxLength(280, ErrorMessage = "Comment cannot be over 280 characters")]
       public string Comments {get;set;}=string.Empty;
    }
}