using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _01_07_2025_tutorial_razor_pages.Pages.Shared.Components.Notifications
{
    public class DefaultModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;
        private readonly IUserContext UserContext;
        public DefaultModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _UserContext)
        {
            UserContext = _UserContext;
            _context = context;
        }

        public User User { get; set; } = default!;

        public async Task OnGetAsync()
        {
            User = UserContext.CurrentUser;
        }

        public async Task<IActionResult> OnPostAsync(string? assignmentName)
        {
            if (assignmentName == null)
            {
                return NotFound();
            }

            var notification = await _context.Notification.FirstOrDefaultAsync(n => n.UserId.Equals(User.Id) && n.AssignmentName.Equals(assignmentName));
            if (notification != null)
            {
                _context.Notification.Remove(notification);
                await _context.SaveChangesAsync();
            }

            return Page();
        }
    }
}