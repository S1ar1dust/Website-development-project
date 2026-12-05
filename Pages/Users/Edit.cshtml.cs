using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _01_07_2025_tutorial_razor_pages.Pages.Users
{
    public class EditModel : PageModel
    {
        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

        private readonly IUserContext UserContext;
        public EditModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _UserContext)
        {
            UserContext = _UserContext;
            _context = context;
        }

        [BindProperty]
        public User User { get; set; } = default!;

        public string Role { get; set; } = "Teacher";



        public async Task<IActionResult> OnGetAsync()
        {
            if (!UserContext.IsAuthenticated)
            {
                return NotFound();
            }

            var user = UserContext.CurrentUser;
            if (user == null)
            {
                return NotFound();
            }
            User = user;

            // Displays User type within string Role
            if (User.IsInstructor == true)
            {
                Role = "Teacher";
            }
            else
            {
                Role = "Student";
            }
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            if (User == null)
            {
                return NotFound();
            }

            //_context.Attach(User).State = EntityState.Modified;
            var userFromDb = UserContext.CurrentUser;
            if (userFromDb == null)
            {
                return NotFound();
            }// Only editable fields

            userFromDb.IsInstructor = User.IsInstructor;
            userFromDb.Email = User.Email;
            userFromDb.Password = User.Password;
            userFromDb.FirstName = User.FirstName;
            userFromDb.LastName = User.LastName;
            userFromDb.BirthDate = User.BirthDate;
            userFromDb.StreetLine1 = User.StreetLine1;
            userFromDb.StreetLine2 = User.StreetLine2;
            userFromDb.City = User.City;
            userFromDb.State = User.State;
            userFromDb.Zip = User.Zip;
            userFromDb.Phone = User.Phone;
            userFromDb.Link1 = User.Link1;
            userFromDb.Link2 = User.Link2;
            try
            {
                // In case for the weird times that user doesn't have a password ¯\_(ツ)_/¯
                var users = from u in _context.User
                            select u;
                var user = await users.FirstOrDefaultAsync(s => s.Email.Equals(User.Email));

                // Get password information for current user
                var passwords = from p in _context.Password
                                select p;
                var password = await passwords.FirstOrDefaultAsync(p => p.Id.Equals(user.Id));

                // Create new salt for user
                
                byte[] passwordSalt = RandomNumberGenerator.GetBytes(16);
                string parsedSalt = BitConverter.ToString(passwordSalt).Replace("-", "");
                byte[] salt = Encoding.Default.GetBytes(parsedSalt);
                
                // Combine inputed user password to salt to hash 
                byte[] tempPassword = salt.Concat(Encoding.UTF8.GetBytes(User.Password)).ToArray();

                // Hash user password
                using (SHA512 shaStr = SHA512.Create())
                {
                    byte[] hashedPassword = shaStr.ComputeHash(tempPassword);
                    string newPassword = BitConverter.ToString(hashedPassword).Replace("-", "");

                    // Save hashed password and salt to user's password
                    if (password == null)
                    {
                        _context.Password.Add(new Password { User = user, Salt = parsedSalt, Hash = newPassword });
                    } else
                    {
                        password.Salt = parsedSalt;
                        password.Hash = newPassword;
                    }
                        
                    
                }// End of using (SHA512 shaStr = SHA512.Create())

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound();

            }
            return RedirectToPage("/Users/Profile");
        }
    }
}
