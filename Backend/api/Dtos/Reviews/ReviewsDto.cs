using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Reviews
{
    public class ReviewsDto
    {
        public int ID {get;set;}
       public int? BookID { get; set; }
       public int Rating {get;set;}
       public string Comments {get;set;}=string.Empty;
       public DateTime CreatedOn {get;set;}=DateTime.Now;
       public string CreatedBy {get;set;} = string.Empty;
    }
}