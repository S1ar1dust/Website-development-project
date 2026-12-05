using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _01_07_2025_tutorial_razor_pages.Models
{
    public class User
    {
        public int Id { get; set; }

        //Sets if the user is a Teacher or a Student.
        [Required]
        public Boolean IsInstructor { get; set; }

        [StringLength(60, MinimumLength = 3)]
        [Required]
        public string Email { get; set; } = string.Empty;

        [StringLength(60, MinimumLength = 3)]
        [Required]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "First Name")]
        [StringLength(60, MinimumLength = 3)]
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Last Name")]
        [StringLength(60, MinimumLength = 3)]
        [Required]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Birth Date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime BirthDate { get; set; }

        [Display(Name = "Phone")]
        [RegularExpression(@"^$|^.{7,15}$",ErrorMessage = "Phone must be between 7 and 15 characters.")]
        public string? Phone { get; set; }

        [StringLength(100), Display(Name = "Link 1")]
        public string? Link1 { get; set; }

        [StringLength(100), Display(Name = "Link 2")]
        public string? Link2 { get; set; }

        // Address fields
        [StringLength(100), Display(Name = "Street Line 1")]
        public string? StreetLine1 { get; set; }

        [StringLength(100), Display(Name = "Street Line 2")]
        public string? StreetLine2 { get; set; }

        [StringLength(50), Display(Name = "City")]
        public string? City { get; set; }

        [Display(Name = "State")]
        [RegularExpression(@"^$|^.{2,2}$", ErrorMessage = "State must be between exactly 2 characters.")]
        public string? State { get; set; }

        [Display(Name = "Zip")]
        [RegularExpression(@"^$|^.{5,9}$", ErrorMessage = "Zip must be between 5 and 9 characters.")]
        public string? Zip { get; set; }

        [StringLength(50), Display(Name = "Country")]
        public string? Country { get; set; }


        

    }

   
}

