using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _01_07_2025_tutorial_razor_pages.Pages.Files
{
    public class DeleteModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;
        private readonly IUserContext UserContext;
        private readonly IWebHostEnvironment Environment;

        public DeleteModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _userContext, IWebHostEnvironment environment)
        {
            _context = context;
            UserContext = _userContext;
            Environment = environment;
        }
        [BindProperty]
        public FileModel File { get; set; }
        public string FullName { get; set; }

        public IActionResult OnGet(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var file = _context.UserFile.FirstOrDefault(f => f.Id == id && f.UserId == UserContext.UserId);

            if (file == null)
            {
                return NotFound();
            }
             
            File = file;

            FullName = $"{UserContext.CurrentUser.FirstName} {UserContext.CurrentUser.LastName}";

            return Page();
        }

        public IActionResult OnPost(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            if (!UserContext.IsAuthenticated)
            {
                return Unauthorized();
            }

            var file = _context.UserFile.FirstOrDefault(f => f.Id == id && f.UserId == UserContext.UserId);

            if (file == null)
            {
                return NotFound();
            }

            string basePath = Path.Combine(Environment.WebRootPath, "temp-files");
            string userFolder = $"User_{UserContext.UserId.Value}";
            string path = Path.Combine(basePath, userFolder, file.FileName);

            System.IO.File.Delete(path);

            _context.UserFile.Remove(file);
            _context.SaveChanges();

            return RedirectToPage("Index");
        }
    }
}
