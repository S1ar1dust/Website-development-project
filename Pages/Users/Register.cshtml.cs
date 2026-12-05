using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using System.Security.Cryptography;
using System.Text;

namespace _01_07_2025_tutorial_razor_pages.Pages.Users;

public class RegisterModel : PageModel
{
    private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;

    public RegisterModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public User User { get; set; } = default!;

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more information, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        
        // Salt and hash password before saving new user to DB
        // Create salt
        byte[] passwordSalt = RandomNumberGenerator.GetBytes(16);
        string Salt = BitConverter.ToString(passwordSalt).Replace("-", "");
        byte[] salt = Encoding.Default.GetBytes(Salt);

        // Combine inputed user password to salt to hash 
        byte[] tempPassword = salt.Concat(Encoding.UTF8.GetBytes(User.Password)).ToArray();

        // Hash user password
        using (SHA512 shaStr = SHA512.Create())
        {
            byte[] hashedPassword = shaStr.ComputeHash(tempPassword);
            string Password = BitConverter.ToString(hashedPassword).Replace("-", "");

            // Save hashed password to the DB
            _context.Password.Add(new Password { User = User, Salt = Salt, Hash = Password });
        }// End of using (SHA512 shaStr = SHA512.Create())
        
        _context.User.Add(User);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Home", new { User.Id });
    }
}
