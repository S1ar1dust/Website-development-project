using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Build.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace _01_07_2025_tutorial_razor_pages.Pages.Users
{
    public class RegistrationModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;
        private readonly IUserContext UserContext;
        public RegistrationModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _UserContext)
        {
            UserContext = _UserContext;
            _context = context;
        }

        [BindProperty]
        public User UserData { get; set; } = default!;
        [BindProperty]
        public Course Course { get; set; } = default!;

        public List<Course> CourseList { get; set; } = new();

        public SelectList? Departments { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? CourseDepartment { get; set; }

        public List<Course> RegistrationList { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (!UserContext.IsAuthenticated)
            {
                return RedirectToPage("/Users/Login"); // go to login
            }

            var user = UserContext.CurrentUser;

            if (user is not null)
            {

                IQueryable<string> departmentQuery = from m in _context.Course
                                                     orderby m.DepartmentCode
                                                     select m.DepartmentCode;

                var courses = from c in _context.Course select c;

                if (!string.IsNullOrEmpty(CourseDepartment))
                {
                    courses = courses.Where(c => c.DepartmentCode == CourseDepartment);
                }
                if (!string.IsNullOrEmpty(SearchString))
                {
                    courses = courses.Where(c => c.CourseName.Contains(SearchString));
                }

                CourseList = await courses.ToListAsync();
                Departments = new SelectList(await departmentQuery.Distinct().ToListAsync());

                RegistrationList = await (
                    from c in _context.Course
                    where (from r in _context.Registration
                    where r.userId == user.Id
                    select r.courseId).Contains(c.Id)
                    select c
                    ).ToListAsync();


                UserData = user;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id, int? courseId)
        {
            var user = UserContext.CurrentUser;
            var course = await _context.Course.FirstOrDefaultAsync(c => c.Id == courseId);

            if (!UserContext.IsAuthenticated)
            {
                return NotFound();
            }

            if (user is not null)
            {
                var RegData = new Registration();

                RegData.userId = user.Id;
                RegData.courseId = course.Id;
                RegData.RegistrationDate = DateTime.Now;
                try
                {
                    _context.Registration.Add(RegData);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                
            }

            return RedirectToPage("./Registration");

        }
    }
}
