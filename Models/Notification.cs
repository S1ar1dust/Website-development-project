using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace _01_07_2025_tutorial_razor_pages.Models
{
    public class Notification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "User Id")]
        [Required]
        public int UserId { get; set; }

        [Display(Name = "Course Code/Number")]
        [StringLength(10, MinimumLength = 1)]
        [Required]
        public required string CourseCodeNumber { get; set; }

        [Display(Name = "Assignment Name")]
        [StringLength(50, MinimumLength = 3)]
        [Required]
        public required string AssignmentName { get; set; }

        [StringLength(9, MinimumLength = 5)]
        [Required]
        public required string Event { get; set; }

        [Required]
        public required char Viewed { get; set; }

        [Display(Name = "Created Date & Time")]
        [Required]
        public required DateTime CreatedDateTime { get; set; }
    }
}
