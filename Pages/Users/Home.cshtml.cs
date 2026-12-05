using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _01_07_2025_tutorial_razor_pages.Pages.Users
{
    public class HomeModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        private readonly IUserContext UserContext;
        public HomeModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _UserContext)
        {
            UserContext = _UserContext;
            _context = context;
        }
        public User User { get; set; } = default!;

        public List<Course> Courses { get; set; } = new();

        public List<Assignment> Assignments { get; set; } = new();


        public async Task<IActionResult> OnGetAsync() //////////////////////////////// TODO: IF THERE IS NO COURSES HAVE A DIFFRENT MESSAGE DISPLAYED. "Looks like you have no Classes how about going to Regestration(student)/Courses(teacher)
        {
            if (!UserContext.IsAuthenticated)
            {
                return RedirectToPage("/Users/Login"); // go to login
            }

            var user = UserContext.CurrentUser;  

            if (user is not null)
            {
                User = user;

                if (User.IsInstructor)
                {
                    Courses = await (
                        from c 
                        in _context.Course
                        where c.UserId == user.Id
                        select c
                        ).ToListAsync();
                }
                else
                {
                    Courses = await (
                        from c in _context.Course
                        join r in _context.Registration
                        on c.Id equals r.courseId
                        where r.userId == user.Id
                        select c
                        ).ToListAsync();

                    Assignments = await (
                        from a in _context.Assignment
                        join r in _context.Registration
                        on a.CourseId equals r.courseId
                        where r.userId == user.Id
                        where a.DueDate >= (DateOnly.FromDateTime(DateTime.Today))
                        orderby a.DueDate ascending
                        select a
                        ).Take(5).ToListAsync();
                }

                return Page();
            }

            return NotFound();
        }

    }
}
