using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _01_07_2025_tutorial_razor_pages.Models
{
    public class StudentDebt
    {

        [Display(Name="UserId")]
        [Required]
        public int Id { get; set; }

        [ForeignKey("Id")]
        public required User User { get; set; }

        
        [Required]
        public double Debt { get; set; }

        [Required]
        public double Paid { get; set; }

    }
}
