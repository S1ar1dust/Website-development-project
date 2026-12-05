using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _01_07_2025_tutorial_razor_pages.Models
{
    public class Password
    {
        [Required]
        public int Id { get; set; }

        [ForeignKey("Id")]
        public required User User { get; set; }

        [StringLength(32, MinimumLength = 32)]
        [Required]
        public required string Salt { get; set; }
  
        [StringLength(128, MinimumLength = 128)]
        [Required]
        public required string Hash { get; set; }
    }
}
