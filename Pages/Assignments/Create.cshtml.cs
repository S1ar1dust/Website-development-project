using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace _01_07_2025_tutorial_razor_pages.Pages.Assignments
{
    public class CreateModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        public CreateModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int CourseId { get; set; }


        public IActionResult OnGet()
        {           
            return Page();
        }


        [BindProperty]
        public Assignment Assignment { get; set; } = default!;


        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();

            }

            Assignment.CourseId = CourseId;

            var courseExists = await _context.Course.FirstOrDefaultAsync(c => c.Id == Assignment.CourseId);

            if (courseExists != null)
            {
                _context.Assignment.Add(Assignment);
                await _context.SaveChangesAsync();

                // Add notifications for assignment creation to noification table for all students enrolled in that course
                var allCourseStudents = await (from r in _context.Registration where r.courseId == Assignment.CourseId select r).ToListAsync();

                if (allCourseStudents != null)
                {
                    foreach (var student in allCourseStudents)
                    {
                        var user = await _context.User.FirstOrDefaultAsync(m => m.Id.Equals(student.userId));

                        if (user != null) {
                            _context.Notification.Add(new Notification
                            {
                                UserId = student.userId,
                                CourseCodeNumber = courseExists.DepartmentCode + courseExists.CourseNumber,
                                AssignmentName = Assignment.Title,
                                Event = "Create",
                                Viewed = '0',
                                CreatedDateTime = DateTime.Now,
                            });

                            await _context.SaveChangesAsync();
                        }
                    }
                }
                
                return RedirectToPage("./Index", new { courseId = Assignment.CourseId });
            }

            return Page();
        }

        public IEnumerable<SelectListItem> SubType { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "T", Text = "Text Entry" },
            new SelectListItem { Value = "F", Text = "File Upload" },
        };
    }
}
