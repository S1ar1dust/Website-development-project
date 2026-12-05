using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace _01_07_2025_tutorial_razor_pages.Models
{
    [PrimaryKey(nameof(UserId), nameof(CourseId))]
    public class StudentCourse
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public int CourseId { get; set; }

        [Display(Name = "Enrolled On")]
        [DataType(DataType.DateTime)]
        [Required]
        public DateTime EnrollmentDateTime { get; set; }
    }
}
