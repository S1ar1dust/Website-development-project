using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace _01_07_2025_tutorial_razor_pages.Models
{
    [PrimaryKey(nameof(Id))]
    public class FileModel
    {
        public int Id { get; set; }
        [Required]
        public string FileName { get; set; }
        [Required]
        public int UserId { get; set; }
    }
}