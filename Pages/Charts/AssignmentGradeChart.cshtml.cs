using _01_07_2025_tutorial_razor_pages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _01_07_2025_tutorial_razor_pages.Pages.Charts
{
    public class AssignmentGradeChartModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        public AssignmentGradeChartModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;
        }

        public List<Submissions> SubmissionsList { get; set; } = new();

        public int? SavedCourseId;

        public void OnGet(int? courseId)
        {
            SubmissionsList = _context.Submissions.ToList();
            SavedCourseId = courseId;
        }
    }
}
