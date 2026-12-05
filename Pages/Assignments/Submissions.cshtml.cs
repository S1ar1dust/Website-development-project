using _01_07_2025_tutorial_razor_pages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _01_07_2025_tutorial_razor_pages.Pages.Assignments
{
    public class SubmissionsModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        public SubmissionsModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int AssignmentId { get; set; }
        
        private IList<User> Students { get; set; } = new List<User>();

        public IList<Submissions> SubmissionsList { get; set; } = default!;

        [BindProperty]
        public Assignment CurrentAssignment { get; set; } = default!;

        public async Task OnGetAsync()
        {
            CurrentAssignment = await _context.Assignment.FirstOrDefaultAsync(a => a.Id == AssignmentId);

            SubmissionsList = await _context.Submissions
                .Where(a => a.AssignmentId == AssignmentId)
                .ToListAsync();

            foreach (var submission in SubmissionsList)
            {
                var tempUser = await _context.User.FirstOrDefaultAsync(s => s.Id == submission.StudentId);
                Students.Add(tempUser);
            }

        }// End of public async Task OnGetAsync()
    }// End of public class SubmissionsModel : PageModel
}// End of namespace _01_07_2025_tutorial_razor_pages.Pages.Assignments
