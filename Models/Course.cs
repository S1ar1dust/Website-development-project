using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _01_07_2025_tutorial_razor_pages.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [StringLength(50, MinimumLength = 3), Display(Name = "Course Name")]
        [Required]
        public required string CourseName { get; set; }

        [StringLength(10, MinimumLength = 2), Display(Name = "Department Code")]
        [Required]
        public string DepartmentCode { get; set; }

        [Display(Name = "Credit Hours")]
        [Required]
        public int CreditHours { get; set; }

        [Required]
        public int Capacity { get; set; }

        [StringLength(150, MinimumLength = 3), Display(Name = "Meeting Location")]
        [Required]
        public required string MeetingLocation { get; set; }

        [StringLength(62, MinimumLength = 3), Display(Name = "Meeting Days")]
        [Required]
        public required string MeetingDays { get; set; }

        [Display(Name = "Start Time")]
        [DataType(DataType.Time)]
        [Required]
        public TimeOnly StartTime { get; set; }

        [Display(Name = "End Time")]
        [DataType(DataType.Time)]
        [Required]
        public TimeOnly EndTime { get; set; }

        [StringLength(8, MinimumLength = 1), Display(Name = "Course Number")]
        [Required]
        public required string CourseNumber { get; set; }
    }
}
