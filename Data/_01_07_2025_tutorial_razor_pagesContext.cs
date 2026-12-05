using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using _01_07_2025_tutorial_razor_pages.Models;

namespace _01_07_2025_tutorial_razor_pages.Data
{
    public class _01_07_2025_tutorial_razor_pagesContext : DbContext
    {
        public _01_07_2025_tutorial_razor_pagesContext (DbContextOptions<_01_07_2025_tutorial_razor_pagesContext> options)
            : base(options)
        {
        }
        public DbSet<_01_07_2025_tutorial_razor_pages.Models.User> User { get; set; } = default!;

        public DbSet<_01_07_2025_tutorial_razor_pages.Models.Course> Course { get; set; } = default!;

        public DbSet<_01_07_2025_tutorial_razor_pages.Models.Assignment> Assignment { get; set; } = default!;

        public DbSet<_01_07_2025_tutorial_razor_pages.Models.Registration> Registration { get; set; } = default!;

        public DbSet<_01_07_2025_tutorial_razor_pages.Models.StudentCourse> StudentCourse { get; set; } = default!;

        public DbSet<_01_07_2025_tutorial_razor_pages.Models.Password> Password { get; set; } = default!;

        public DbSet<_01_07_2025_tutorial_razor_pages.Models.FileModel> UserFile {  get; set; } = default!;

        public DbSet<_01_07_2025_tutorial_razor_pages.Models.UserProfilePic> UserProfilePics { get; set; } = default!;
        public DbSet<_01_07_2025_tutorial_razor_pages.Models.StudentDebt> StudentDebt { get; set; } = default!;

        public DbSet<_01_07_2025_tutorial_razor_pages.Models.Submissions> Submissions { get; set; } = default!;

        public DbSet<_01_07_2025_tutorial_razor_pages.Models.Notification> Notification { get; set; } = default!;
    }
}
