using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Stripe;
using Stripe.Checkout;
using _01_07_2025_tutorial_razor_pages.Pages.Users;
using Microsoft.AspNetCore.Components;

namespace _01_07_2025_tutorial_razor_pages.Pages.Payment
{
    public class UserPaymentModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        public UserPaymentModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
        {
            _context = context;        
        }
        
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            var tempUser = await _context.User.FirstOrDefaultAsync(m => m.Id == id);

            var tempStudentDebts = from d in _context.StudentDebt
                               select d;
            var CurrentUserDEBT = await tempStudentDebts.FirstOrDefaultAsync(d => d.Id.Equals(tempUser.Id));

            // Get all current classes the student is registered for
            var registeredCourses = await (from c in _context.Course join r in _context.Registration on c.Id equals r.courseId where r.userId == tempUser.Id select c).ToListAsync();

            int currentDebt = 0;
            int totalCreditHours = 0;

            // Calculate current user debt based on the number
            for (int i = 0; i < registeredCourses.Count; i++)
            {
                totalCreditHours += registeredCourses[i].CreditHours;
            }// End of for
            currentDebt = totalCreditHours * 400;

            // Check if the user has debt yet
            if (CurrentUserDEBT == null)
            {
                _context.StudentDebt.Add(new StudentDebt { User = tempUser, Debt = currentDebt, Paid = 0 });
                await _context.SaveChangesAsync();
                ViewData["CurrentDebt"] = currentDebt;
            } else
            {
                CurrentUserDEBT.Debt = currentDebt;
                await _context.SaveChangesAsync();
                ViewData["CurrentDebt"] = CurrentUserDEBT.Debt - CurrentUserDEBT.Paid;
            }// End of if else 
            
            ViewData["Id"] = new SelectList(_context.User, "Id", "Email");
            return Page();
        }

        [BindProperty]
        public StudentDebt StudentDebt { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int? id)
        {
            ModelState.Remove("StudentDebt.User");

            var user = await _context.User.FirstOrDefaultAsync(m => m.Id == id);

            // Get all current classes the student is registered for
            var registeredCourses = await (from c in _context.Course join r in _context.Registration on c.Id equals r.courseId where r.userId == user.Id select c).ToListAsync();

            // Get the students current debt
            var studentDebts = from d in _context.StudentDebt
                               select d;
            var currentUserDebt = await studentDebts.FirstOrDefaultAsync(d => d.Id.Equals(user.Id));

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // If student is paying more than they owe set it automatically to the amount they owe to not over pay
            if ((currentUserDebt.Debt - currentUserDebt.Paid) <= 0)
            {
                return Page();
            }
            else if ((currentUserDebt.Debt - currentUserDebt.Paid) < StudentDebt.Paid)
            {
                StudentDebt.Paid = (currentUserDebt.Debt - currentUserDebt.Paid);
            }

            // Add Stripe API payment here
            // Charge amount of StudentDebt.Paid
            var domain = "https://localhost:7040";
            var options = new SessionCreateOptions
            {
                CustomerEmail = user.Email,
                LineItems = new List<SessionLineItemOptions>
                {
                  new SessionLineItemOptions
                  {          
                      PriceData = new SessionLineItemPriceDataOptions
                      {
                        UnitAmount = (long)StudentDebt.Paid * 100,
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Course Payment",
                        },
                      },
                      Quantity = 1,
                  },
                },
                Mode = "payment",
                SuccessUrl = domain + "/Payment/PaymentSuccess?id=" + user.Id + "&payment_amount=" + (long)StudentDebt.Paid + "&session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = domain + "/Payment/UserPayment?id=" + user.Id,
                
            };

            var service = new SessionService();
            Session session = await service.CreateAsync(options);
            
            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }
    }
}
