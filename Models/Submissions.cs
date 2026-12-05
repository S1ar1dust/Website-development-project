using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _01_07_2025_tutorial_razor_pages.Models
{
    [PrimaryKey(nameof(StudentId), nameof(AssignmentId))]
    public class Submissions
    {
        [Required]
        [ForeignKey(nameof(User))]
        public int StudentId { get; set; }

        public User? User { get; set; } = default!;

        [Required]
        [ForeignKey(nameof(Assignment))]
        public int AssignmentId { get; set; }

        public Assignment? Assignment { get; set; } = default!;

        [ForeignKey(nameof(File))]
        public int? FileId { get; set; }

        public FileModel? File { get; set; } = default;

        public string? TextSubmission { get; set; }

        public DateTime? SubmitDate { get; set; }

        public float? ScoredGrade { get; set; }
    }
}
