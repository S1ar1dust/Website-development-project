using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _01_07_2025_tutorial_razor_pages.Pages.Users
{
    public class ProfileModel : PageModel
    {

        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;
        private readonly IUserContext UserContext;
        public ProfileModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _UserContext)
        {
            UserContext = _UserContext;
            _context = context;
        }
        public User User { get; set; } = default!;
        public string Role { get; set; } = "Teacher";
        public string ImageAddress { get; set; } = "/temp-files/blank-profile-picture.png";
        public async Task<IActionResult> OnGetAsync()
        {
            var id = UserContext.UserId;
            if (!UserContext.IsAuthenticated) // if you got a the user id some way other then login or havent logded in.
            {
                return RedirectToPage("/Users/Login"); // go to login
            }

            User = UserContext.CurrentUser;

            // Displays User type within string Role
            if (User is null)
            {
                return NotFound();  
            }

            Role = User.IsInstructor ? "Teacher" : "Student";


            var profilePic =  _context.UserProfilePics.Include(p => p.File).FirstOrDefault(p => p.UserId == id);

            string userFolder = $"User_{UserContext.UserId.Value}";

            if (profilePic?.File != null)
            {
                ImageAddress = $"/temp-files/{userFolder}/{profilePic.File.FileName}";
            }

            return Page(); //continue on to page
        }
    }
}
