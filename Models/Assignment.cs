using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace _01_07_2025_tutorial_razor_pages.Models
{
    public class Assignment
    {
        public int Id { get; set; }

        [Display(Name = "Course Id")]
        [BindProperty]
        [Required]
        public int CourseId { get; set; }

        public Course? Course { get; set; } = default!;

        [StringLength(50, MinimumLength = 3), Display(Name = "Assignment Title")]
        [Required]
        public required string Title { get; set; }

        public string? Description { get; set; } = "";

        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateOnly DueDate { get; set; }

        [Display(Name = "Time")]
        [DataType(DataType.Time)]
        [DisplayFormat(DataFormatString = "{0:hh:mm tt}", ApplyFormatInEditMode = true)]
        [Required]
        public TimeOnly DueTime { get; set; }

        [Display(Name = "Max Points")]
        [Required]
        public int MaxPoints { get; set; }

        [StringLength(2), Display(Name = "Submission Type")]
        [Required]
        public required string SubmissionType { get; set; }

        //public Assignment()
        //{
        //    CourseId = 0;
        //    Title = "No Title";
        //    MaxPoints = 10;
        //    SubmissionType = "F";
        //}

        //public Assignment(int Id, string title, int points, string type)
        //{
        //    CourseId = Id;
        //    Title = title;
        //    MaxPoints = points;
        //    SubmissionType = type;
        //}

    }
}
