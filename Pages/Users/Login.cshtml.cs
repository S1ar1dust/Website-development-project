using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Build.Tasks;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _01_07_2025_tutorial_razor_pages.Pages.Users;


public class LoginModel : PageModel
{
    private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;
    private readonly IUserContext UserContext;

    public LoginModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _userContext)
    {
        _context = context;
        UserContext = _userContext;
    }

    public IList<User> User { get;set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? SearchEmail { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SearchPassword { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var users = from u in _context.User
                    select u;

        var passwords = from p in _context.Password
                    select p;

        if (!string.IsNullOrEmpty(SearchEmail) && !string.IsNullOrEmpty(SearchPassword))
        {
            // Pull salt and hash from Db where Email == s.Email
            try
            {
                var user = await users.FirstOrDefaultAsync(s => s.Email.Equals(SearchEmail));
                var password = await passwords.FirstOrDefaultAsync(p => p.Id.Equals(user.Id));

                string newHash = string.Empty;

                // Hash inputed password with DB salt
                // Combine inputed user password to salt to hash 
                byte[] salt = Encoding.Default.GetBytes(password.Salt);
                byte[] tempPassword = salt.Concat(Encoding.UTF8.GetBytes(SearchPassword)).ToArray();

                // Hash user password
                using (SHA512 shaStr = SHA512.Create())
                {

                    byte[] hashedPassword = shaStr.ComputeHash(tempPassword);
                    newHash = BitConverter.ToString(hashedPassword).Replace("-", "");
                }// End of using (SHA512 shaStr = SHA512.Create())

                // Compare Newly Hashed password with DB hash and check if user exists then login
                if (user != null && password.Hash == newHash)
                {
                    // Successful login - redirect to Welcome page with user id
                    HttpContext.Session.SetInt32("UserId", user.Id); // Experementing with Sessions in files.
                    return RedirectToPage("./Home");
                }
            }
            catch (Exception ex)
            {
                User = await users.ToListAsync();
                return Page();
            }
  
        }

        User = await users.ToListAsync();
        return Page();
    }
    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Remove("UserId");   // clears the Session.
        return RedirectToPage("/Users/Login");
    }
}
