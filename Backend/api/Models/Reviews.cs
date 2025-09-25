using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    [Table("Reviews")]
    public class Reviews
    {
       public int ID {get;set;}
       public int? BookID { get; set; }
       public Books? Book {get;set;}
       public int Rating {get;set;}
       public string Comments {get;set;}=string.Empty;
       public DateTime CreatedOn {get;set;}=DateTime.Now;
       public string UsersId {get;set;}
       public Users Users {get;set;}
    }
}