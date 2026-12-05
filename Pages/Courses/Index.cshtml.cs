using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _01_07_2025_tutorial_razor_pages.Pages.Courses
{
    public class IndexModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        private readonly IUserContext UserContext;
        public IndexModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _UserContext)
        {
            UserContext = _UserContext;
            _context = context;
        }

        public IList<Course> Course { get;set; } = default!;
        public User User { get; set; } = default!;

        public string usersFullName;

        public async Task OnGetAsync()
        {
            var id = UserContext.UserId;
            if (!UserContext.IsAuthenticated) // if you got a the user id some way other then login or havent logded in.
            {
                RedirectToPage("/Users/Login"); // go to login
            }

            Course = await _context.Course.Where(c => c.UserId == UserContext.UserId).ToListAsync();
        }
    }
}
