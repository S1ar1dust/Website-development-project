using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;

namespace _01_07_2025_tutorial_razor_pages.Pages.Courses
{
    public class DetailsModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        public DetailsModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;
        }

        public Course Course { get; set; } = default!;

        //ABSURD ADDED LISTS
        public List<Submissions> SubmissionsList { get; set; }
        public List<Assignment> AssignmentsList { get; set; }
        public List<int> assignmentIds { get; set; }
        public List<User> RegisteredUserList { get; set; }
        // END OF LISTS ADDED

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Course.FirstOrDefaultAsync(m => m.Id == id);

            if (course is null)
            {
                return NotFound();

            }

            Course = course;

            // THIS IS WHERE THE ABSURD CODE IS
            RegisteredUserList = await (
                from u in _context.User
                where (from r in _context.Registration
                       where r.courseId == Course.Id
                       select r.userId).Contains(u.Id)
                select u
            ).ToListAsync();

            AssignmentsList = await _context.Assignment
                .Where(a => a.CourseId == Course.Id)
                .ToListAsync();

            // Submissions for those assignments
            assignmentIds = AssignmentsList.Select(a => a.Id).ToList();

            SubmissionsList = await _context.Submissions
                .Where(s => assignmentIds.Contains(s.AssignmentId)).ToListAsync();

            // THIS IS WHERE THE ABSURD CODE ENDS

            return Page();

        }
    }
}
