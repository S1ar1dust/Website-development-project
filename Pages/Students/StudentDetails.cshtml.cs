using _01_07_2025_tutorial_razor_pages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace _01_07_2025_tutorial_razor_pages.Pages.Students
{
    public class StudentDetailsModel : PageModel
    {
        private readonly Data._01_07_2025_tutorial_razor_pagesContext _context;

        public StudentDetailsModel(Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;
        }

        public User User { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.User.FirstOrDefaultAsync(m => m.Id == id);

            if (user is not null)
            {
                User = user;

                return Page();
            }

            return NotFound();
        }

    }
}
