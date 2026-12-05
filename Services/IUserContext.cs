using _01_07_2025_tutorial_razor_pages.Models;

namespace _01_07_2025_tutorial_razor_pages.Services
{
    public interface IUserContext
    {
        int? UserId { get; }
        User? CurrentUser { get; }
        bool IsInstructor { get;}
        bool IsAuthenticated { get; }
    }
}
