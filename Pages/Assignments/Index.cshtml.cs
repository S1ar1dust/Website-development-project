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
    public class IndexModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        public IndexModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int CourseId { get; set; }

        //public Course Course { get; set; }
        public IList<Assignment> AssignmentList { get;set; } = default!;

        public List<Submissions> SubmissionsList { get; set; } = new();


        public async Task OnGetAsync()
        {
            AssignmentList = await _context.Assignment
                .Where(a => a.CourseId == CourseId)
                .ToListAsync();

            SubmissionsList = await _context.Submissions.ToListAsync();
        }
    }
}
