using _01_07_2025_tutorial_razor_pages.Data;
//using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.IO;

// Reference: https://youtu.be/Vdg3NsSdQ1s (download)
// Reference: https://youtu.be/T4Ft_gpXAXk (upload)
namespace _01_07_2025_tutorial_razor_pages.Pages.Files
{
    public class ProfilePicModel : PageModel
    {
        public string Message { get; set; }

        public List<FileModel> Files { get; set; } = new();

        public int? UserId => UserContext.UserId;
        public string? CurrentProfilePicName { get; set; }



        private readonly IWebHostEnvironment Environment;
        private readonly _01_07_2025_tutorial_razor_pagesContext db;
        private readonly IUserContext UserContext;

        public ProfilePicModel(IWebHostEnvironment _environment, _01_07_2025_tutorial_razor_pagesContext _db, IUserContext _userContext)
        {
            Environment = _environment;
            UserContext = _userContext;
            db = _db;
        }

        

        public void OnGet()
        {

            // Modifying to use User Id as a check in FileModel

            if (!UserId.HasValue)
            {
                Files = new List<FileModel>();
            }
            int currentUserId = UserContext.UserId.Value;

            // Get all files belonging to this user from the DB
            LoadPageData(currentUserId);
        }
        public IActionResult OnPostSelectProfilePic(string SelectProfilePic)
        {
           
            if ( string.IsNullOrEmpty(SelectProfilePic))
            {
                Message = "Please select a valid file.";
                return Page();
            }

            int currentUserId = UserContext.UserId ?? 0;

            if (!UserContext.IsAuthenticated)
            {
                return Unauthorized();
            }

            var file = db.UserFile.FirstOrDefault(f => f.UserId == currentUserId && f.FileName == SelectProfilePic);
            if (file == null)
            {
                Message = "Invalid file selection.";
                LoadPageData(currentUserId);
                return Page();
            }

            var profilePic = db.UserProfilePics.FirstOrDefault(p => p.UserId == currentUserId);
            if (profilePic == null)
            {
                profilePic = new UserProfilePic
                {
                    UserId = currentUserId,
                    FileId = file.Id
                };
                db.UserProfilePics.Add(profilePic);
            }
            else
            {
                profilePic.FileId = file.Id;
                db.UserProfilePics.Update(profilePic);
            }
            db.SaveChanges();

            Message = $"Profile picture updated to {SelectProfilePic}";

            LoadPageData(currentUserId);
           

            return Page();
        }

        private void LoadPageData(int userId)
        {
            var imageExtenstions = new[] { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp" };
            Files = db.UserFile
                       .Where(f => f.UserId == userId && imageExtenstions.Any(ext => f.FileName.ToLower().EndsWith(ext)))
                       .ToList();

            var profilePic = db.UserProfilePics
                .Include(p => p.File)
                .FirstOrDefault(p => p.UserId == userId);

            CurrentProfilePicName = profilePic?.File?.FileName;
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
            var imageExtenstions = new[] { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp" };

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

            // Checks if file in posted file is all the correct file type.
            foreach (var file in postedFiles)
            {
                if (file == null || file.Length == 0)
                {
                    throw new Exception("One or more files are empty.");
                }

                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!imageExtenstions.Contains(extension))
                {
                    this.Message += string.Format("<b>{0}</b> Invalid file type: <br/>", file.FileName);
                    throw new Exception($"Invalid file type: {file.FileName}");
                }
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
