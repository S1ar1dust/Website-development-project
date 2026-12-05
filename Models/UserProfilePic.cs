using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _01_07_2025_tutorial_razor_pages.Models
{

    public class UserProfilePic
    {
        [Key]
        [ForeignKey(nameof(User))]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UserId { get; set; }

        [Required]
        [ForeignKey(nameof(FileModel))]
        public int FileId { get; set; }

        // Confirms connection between the two tables, if the future is needed to delete a user it deletes there files here as well. 
        //public User User { get; set; } 

        public FileModel? File {  get; set; }
    }

}
