using _01_07_2025_tutorial_razor_pages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _01_07_2025_tutorial_razor_pages.Pages.Payment
{
    public class Payment_successModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        public Payment_successModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync(int? id, double payment_amount)
        {
            ViewData["AmountPaid"] = payment_amount;

            var user = await _context.User.FirstOrDefaultAsync(m => m.Id == id);

            // Get all current classes the student is registered for
            var registeredCourses = await (from c in _context.Course join r in _context.Registration on c.Id equals r.courseId where r.userId == user.Id select c).ToListAsync();

            // Get the students current debt
            var studentDebts = from d in _context.StudentDebt
            select d;
            var currentUserDebt = await studentDebts.FirstOrDefaultAsync(d => d.Id.Equals(user.Id));


            // Check if the user has/had a Balance at anytime
            if (currentUserDebt == null)
            {
                int currentDebt = 0;
                int totalCreditHours = 0;

                // Calculate current user debt based on the number
                for (int i = 0; i < registeredCourses.Count; i++)
                {
                    totalCreditHours += registeredCourses[i].CreditHours;
                }// End of for

                currentDebt = totalCreditHours * 400;

                // If student is paying more than they owe set it automatically to the amount they owe to not over pay
                if (payment_amount > currentDebt)
                {
                    payment_amount = currentDebt;
                }
            }
            else
            {
                //Check to see of debt amount has changed
                int currentDebt = 0;
                int totalCreditHours = 0;

                // Calculate current user debt based on the number
                for (int i = 0; i < registeredCourses.Count; i++)
                {
                    totalCreditHours += registeredCourses[i].CreditHours;
                }// End of for

                currentUserDebt.Debt = totalCreditHours * 400;

                // If student is paying more than they owe set it automatically to the amount they owe to not over pay
                if (payment_amount > currentUserDebt.Debt)
                {
                    payment_amount = currentUserDebt.Debt - currentUserDebt.Paid;
                }

                currentUserDebt.Paid += payment_amount;
                
            }

            await _context.SaveChangesAsync();
            return Page();
        }
    }
}
