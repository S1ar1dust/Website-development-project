using _01_07_2025_tutorial_razor_pages.Data;
//using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;

// Reference: https://youtu.be/Vdg3NsSdQ1s (download)
// Reference: https://youtu.be/T4Ft_gpXAXk (upload)
namespace _01_07_2025_tutorial_razor_pages.Pages.Files
{
    public class IndexModel : PageModel
    {
        public string Message { get; set; }

        public List<FileModel> Files { get; set; }

        private readonly IWebHostEnvironment Environment;
        private readonly _01_07_2025_tutorial_razor_pagesContext db;
        private readonly IUserContext UserContext;

        public IndexModel(IWebHostEnvironment _environment, _01_07_2025_tutorial_razor_pagesContext _db, IUserContext _userContext)
        {
            Environment = _environment;
            UserContext = _userContext;
            db = _db;
        }

        public int? UserId => UserContext.UserId;

        public void OnGet()
        {
            /*if (!Directory.Exists(Path.Combine(Environment.WebRootPath, "temp-files")))
            {
                return;
            }

            string[] filePaths = Directory.GetFiles(Path.Combine(Environment.WebRootPath, "temp-files/"));

            
            foreach (string filePath in filePaths)
            {
                Files.Add(new FileModel { FileName = Path.GetFileName(filePath) });
            }*/

            // Modifying to use User Id as a check in FileModel

            if (!UserId.HasValue)
            {
                Files = new List<FileModel>();
            }

            int currentUserId = UserContext.UserId.Value;

            // Get all files belonging to this user from the DB
            Files = db.UserFile
                       .Where(f => f.UserId == currentUserId)
                       .ToList();
        }

        public FileResult OnGetDownloadFile(string fileName)
        {
            if (!UserContext.UserId.HasValue)
            {
                throw new UnauthorizedAccessException();
            }

            string basePath = Path.Combine(Environment.WebRootPath, "temp-files");

            string userFolderName = $"User_{UserContext.UserId.Value}";
            string userPath = Path.Combine(basePath, userFolderName);

            string oldPath = Path.Combine(basePath, fileName);
            string newPath = Path.Combine(userPath, fileName);

            string path;

            if (System.IO.File.Exists(newPath))
            {
                path = newPath;
            }
            else if (System.IO.File.Exists(oldPath))
            {
                if (!Directory.Exists(userPath))
                {
                    Directory.CreateDirectory(userPath);
                }

                newPath = Path.Combine(userPath, fileName);

                System.IO.File.Move(oldPath, newPath, true);
                path = newPath;
            }
            else
            {
                throw new FileNotFoundException("File not found.");
            }

            byte[] bytes = System.IO.File.ReadAllBytes(path);

            return File(bytes, "application/octet-stream", fileName);
        }

        public IActionResult OnPostUpload(List<IFormFile> postedFiles)
        {
            if (postedFiles == null)
            {
                throw new Exception("postedFiles is NULL");
            }

            if (!postedFiles.Any())
            {
                throw new Exception("postedFiles is EMPTY");
            }

            if (!UserContext.UserId.HasValue)
            {
                return Unauthorized();
            }

            

            string wwwPath = this.Environment.WebRootPath;
            string contentPath = this.Environment.ContentRootPath;

            string basePath = Path.Combine(wwwPath, "temp-files");

            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }


            // create a UserFolderName 
            string UserFolderName = $"User_{UserContext.UserId.Value}";

            string userPath = Path.Combine(basePath, UserFolderName);

            if (!Directory.Exists(userPath))
            {
                Directory.CreateDirectory(userPath);
            }

            List<string> uploadedFiles = new List<string>();
            foreach (IFormFile postedFile in postedFiles)
            {
                string fileName = Path.GetFileName(postedFile.FileName);
                string fullPath = Path.Combine(userPath, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    postedFile.CopyTo(stream);
                    //uploadedFiles.Add(fileName);
                    this.Message += string.Format("<b>{0}</b> uploaded.<br/>", fileName);
                }

                var fileModel = new FileModel
                {
                    FileName = fileName,
                    UserId = UserContext.UserId.Value,
                };

                db.UserFile.Add(fileModel);
            }
            db.SaveChanges();
            return RedirectToPage();
        }
    }
}
