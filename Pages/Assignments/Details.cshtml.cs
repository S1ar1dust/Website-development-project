

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;

namespace _01_07_2025_tutorial_razor_pages.Pages.Assignments
{
    public class DetailsModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        public DetailsModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;
        }

        public Assignment Assignments { get; set; } = default!;
        public string? CourseName => Assignments?.Course?.CourseName;
        public string SubmissionTypeDisplay => Assignments.SubmissionType == "T" ? "Text Entry" : "File Upload";

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var assignment = await _context.Assignment
                .Include(a => a.Course)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (assignment is not null)
            {
                Assignments = assignment;

                return Page();
            }

            return NotFound();
        }
    }
}
