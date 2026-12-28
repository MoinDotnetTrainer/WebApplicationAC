using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationAC.Models
{
  
    public class BooksModel
    {
        [Key]
        public int BookID { get; set; }
        [Required]
        public string BookName { get; set; }
        [Required]
        public int Qty { get; set; }
        [Required]
        public int Price { get; set; }
    }
}
