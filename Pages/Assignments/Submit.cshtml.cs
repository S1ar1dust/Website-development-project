using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Build.Execution;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace _01_07_2025_tutorial_razor_pages.Pages.Assignments
{
    public class SubmitModel : PageModel
    {
        

        private readonly IWebHostEnvironment Environment;
        private readonly _01_07_2025_tutorial_razor_pagesContext _context;
        private readonly IUserContext UserContext;

        public SubmitModel(IWebHostEnvironment _environment, _01_07_2025_tutorial_razor_pagesContext _db, IUserContext _userContext)
        {
            Environment = _environment;
            UserContext = _userContext;
            _context = _db;
        }

        public List<Submissions> SubmissionsList { get; set; }

        public Assignment Assignment { get; set; } = default!;

        public Course Course { get; set; } = default!;

        public Submissions? currentSubmition { get; set; } = default!;

        [BindProperty]
        public string SubmissionText { get; set; }

        [BindProperty]
        public IFormFile[] PostedFiles { get; set; }

        [BindProperty]
        public float? GradeInput { get; set; }

        public string Message { get; set; }

        public List<FileModel> Files { get; set; }

        public int? UserId => UserContext.UserId;

        public string? DisplayGrade = "____";

        

        public IActionResult OnGet(int id, int? studentId)
        {
            Assignment = _context.Assignment.FirstOrDefault(a => a.Id == id);

            if (Assignment == null)
            {
                return NotFound();
            }

            Course = _context.Course.FirstOrDefault(a => a.Id == Assignment.CourseId);

            if (!UserContext.UserId.HasValue)
            {
                return Unauthorized();
            }

            SubmissionsList = _context.Submissions
                .Where(a => a.AssignmentId == Assignment.Id)
                .ToList();

            int currentUserId = UserContext.UserId.Value;

            if (!UserId.HasValue)
            {
                Files = new List<FileModel>();
            }

            if (studentId == null) // if no other student id is passed in use current user id as student as that means it is a student acesseing the page
            { 
                
                currentSubmition = _context.Submissions.Include(s => s.File).FirstOrDefault(a => a.StudentId == UserId && a.AssignmentId == id);
            }
            else if (studentId.HasValue) // if studentId has a value it means a instrucutre is the one acessing the page. 
            {
                currentSubmition = _context.Submissions.Include(s => s.File).FirstOrDefault(a => a.StudentId == studentId && a.AssignmentId == id);
            }

            if(currentSubmition != null && Assignment.SubmissionType == "T")
            {
                SubmissionText = currentSubmition.TextSubmission;
            }

            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int id)
        {
            Assignment = _context.Assignment.FirstOrDefault(a => a.Id == id);

            if (Assignment == null)
            {
                return NotFound();
            }

            Course = _context.Course.FirstOrDefault(a => a.Id == Assignment.CourseId);

            return Page();
        }
        

        public async Task<IActionResult> OnPostTextSubmit(int id, string SubmissionText)
        {
            Assignment = _context.Assignment.FirstOrDefault(a => a.Id == id);

            if (Assignment == null)
            {
                return NotFound();
            }

            if (!UserContext.UserId.HasValue)
            {
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(SubmissionText)){
                ModelState.AddModelError("", "Text submission cannot be empty.");
                return Page();
            }


            var existingSubmission = await _context.Submissions
                .FirstOrDefaultAsync(s =>
                    s.AssignmentId == id &&
                    s.StudentId == UserContext.UserId.Value);

            if (existingSubmission != null)
            {
                existingSubmission.TextSubmission = SubmissionText;
                existingSubmission.SubmitDate = DateTime.Now;
            }
            else
            {
                _context.Submissions.Add(fillSubmition(id, null, SubmissionText));
            }

            await _context.SaveChangesAsync();

            Message = "Text submitted successfully!";
            return Page();
        }

        public async Task<IActionResult> OnPostUpload(int id)
        {
            if (PostedFiles == null || !PostedFiles.Any())
            {
                Message = "No files selected";
                return Page();
            }

            string wwwPath = this.Environment.WebRootPath;
            string contentPath = this.Environment.ContentRootPath;

            string path = Path.Combine(wwwPath, "temp-files");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string userFolder = $"User_{UserContext.UserId.Value}";

            string userPath = Path.Combine(path, userFolder);

            if (!Directory.Exists(userPath))
            {
                Directory.CreateDirectory(userPath);
            }

            List<string> uploadedFiles = new List<string>();
            foreach (IFormFile postedFile in PostedFiles)
            {
                string fileName = Path.GetFileName(postedFile.FileName);

                string fullPath = Path.Combine(userPath, fileName);

                using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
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
                

                if (fileModel == null && string.IsNullOrEmpty(SubmissionText))
                {
                    ModelState.AddModelError("", "You must submit either a file or text.");
                    return Page();
                }

                _context.UserFile.Add(fileModel);
                await _context.SaveChangesAsync();

                var existingSubmission = await _context.Submissions
                .FirstOrDefaultAsync(s =>
                    s.AssignmentId == id &&
                    s.StudentId == UserContext.UserId.Value);

                if (existingSubmission != null)
                {
                    existingSubmission.File = fileModel;
                    existingSubmission.TextSubmission = null;
                    existingSubmission.SubmitDate = DateTime.Now;
                }
                else
                {
                    _context.Submissions.Add(fillSubmition(id, fileModel, null));
                }

                await _context.SaveChangesAsync();

            }

            Message = "File(s) uploaded successfully!";
            return RedirectToPage(new { id });
        }

        private Submissions fillSubmition(int id, FileModel fileModel, String SubmissionText)
        {
            if (!UserContext.UserId.HasValue)
            {
                throw new InvalidOperationException("User not authenticated.");
            }
            var submission = new Submissions
            {
                StudentId = UserContext.UserId.Value,
                AssignmentId = id,
                File = fileModel,
                TextSubmission = SubmissionText,
                ScoredGrade = null,
                SubmitDate = DateTime.Now
            };
            return submission;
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

        public async Task<IActionResult> OnPostSaveGradeAsync(int id, int? studentId)
        {
            if (id == null || studentId == null)
            {
                return Page();
            }
            var submission = await _context.Submissions.FirstOrDefaultAsync(s => s.StudentId == studentId && s.AssignmentId == id);
            
            if (submission != null)
            {
                submission.ScoredGrade = GradeInput;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { id, studentId}
            );
        }


    }
}
