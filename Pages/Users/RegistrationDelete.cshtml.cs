using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Stripe.Tax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Threading.Tasks;

namespace _01_07_2025_tutorial_razor_pages.Pages.Users
{
    public class RegistrationDeleteModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        public RegistrationDeleteModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Models.Registration Registration { get; set; } = default!;

        public int returnId = 0;
        public int currRegId;

        public async Task<IActionResult> OnGetAsync(int? courseId, int? userId)
        {
            if (courseId == null)
            {
                return NotFound();
            }

            var registration = await _context.Registration.FirstOrDefaultAsync(m => m.courseId == courseId && m.userId == userId);

            if (registration is not null)
            {
                Registration = registration;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? courseId, int? userId)
        {
            if (courseId == null)
            {
                return NotFound();
            }

            currRegId = await (from r in _context.Registration
                               where r.userId == userId
                               where r.courseId == courseId
                               select r.Id)
                  .FirstOrDefaultAsync();

            var registration = await _context.Registration.FindAsync(currRegId);
            if (registration != null)
            {
                returnId = registration.userId;

                Registration = registration;
                _context.Registration.Remove(Registration);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Registration");
        }
    }
}
