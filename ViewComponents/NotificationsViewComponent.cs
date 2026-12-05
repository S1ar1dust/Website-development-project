using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _01_07_2025_tutorial_razor_pages.ViewComponents
{
    [ViewComponent(Name = "Notifications")]
    public class NotificationsViewComponent : ViewComponent
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;
        private readonly IUserContext UserContext;

        public NotificationsViewComponent(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _UserContext)
        {
            UserContext = _UserContext;
            _context = context;
        }

        new public User User { get; set; } = default!;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            User = UserContext.CurrentUser;

            if (User != null)
            {
                var notificationList = await _context.Notification
               .Where(n => n.UserId.Equals(User.Id))
               .OrderBy(n => n.CreatedDateTime)
               .ToListAsync();

                foreach (var item in notificationList)
                {
                    //item.Viewed = '0';
                }

                return View(notificationList);
            }

            return View();
        }
    }
}
