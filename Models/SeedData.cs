using _01_07_2025_tutorial_razor_pages.Models;
using Microsoft.EntityFrameworkCore;
using _01_07_2025_tutorial_razor_pages.Data;

namespace RazorPagesMovie.Models;
// Note instances of "RazorPagesMovieContext" replaced with "_01_07_2025_tutorial_razor_pagesContext"

// Note when Rating was added as a new property to the Movie model, the database had to be updated via a new migration:
//      Tools > NuGet Package Manager > Package Manager Console
//      Add-Migration Rating
//      Update-Database

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new _01_07_2025_tutorial_razor_pagesContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<_01_07_2025_tutorial_razor_pagesContext>>()))
        {

            


            // Seed User data next
            if (context == null || context.User == null)
            {
                throw new ArgumentNullException("Null RazorPagesMovieContext: User");
            }

            // Look for any User.
            if (!context.User.Any())
            {
                context.User.AddRange(
                    new User
                    {
                        IsInstructor = true,
                        Email = "admin@gmail.com",
                        Password = "admin",
                        FirstName = "admin",
                        LastName = "admin",
                        BirthDate = DateTime.Parse("1980-1-1"),
                        
                    },

                    new User
                    {
                        IsInstructor = false,
                        Email = "pork@gmail.com",
                        Password = "porkman",
                        FirstName = "Peter",
                        LastName = "Porkins",
                        BirthDate = DateTime.Parse("1972-7-21"),
                        
                    },

                    new User
                    {
                        IsInstructor = true,
                        Email = "steak@gmail.com",
                        Password = "steakman",
                        FirstName = "Steven",
                        LastName = "Steakins",
                        BirthDate = DateTime.Parse("1973-8-22"),
                        
                    },

                    new User
                    {
                        IsInstructor = false,
                        Email = "poultry@gmail.com",
                        Password = "poultryman",
                        FirstName = "Paul",
                        LastName = "Poultrins",
                        BirthDate = DateTime.Parse("1974-9-23"),
                        
                    }

                );
                context.SaveChanges();
            }

            // Look for any Courses.
            if (!context.Course.Any())
            {
                context.Course.AddRange(

                    new Course
                    {
                        UserId = 1,
                        CourseName = "CS Software Engineering II 3750",
                        CreditHours = 4,
                        Capacity = 30,
                        MeetingLocation = "Norad Room 325",
                        MeetingDays = "MW",
                        StartTime = TimeOnly.Parse("8:30 AM"),
                        EndTime = TimeOnly.Parse("10:20 AM"),
                        CourseNumber = "3750"
                    }, 
                    new Course
                    {
                        UserId = 1,
                        CourseName = "CS Software Engineering I 2450",
                        CreditHours = 4,
                        Capacity = 30,
                        MeetingLocation = "Norad Room 325",
                        MeetingDays = "MW",
                        StartTime = TimeOnly.Parse("10:30 AM"),
                        EndTime = TimeOnly.Parse("12:20 PM"),
                        CourseNumber = "2450"
                    },
                    new Course
                    {
                        UserId = 1,
                        CourseName = "CS Operating Systems 3100",
                        CreditHours = 4,
                        Capacity = 30,
                        MeetingLocation = "Norad Room 330",
                        MeetingDays = "MW",
                        StartTime = TimeOnly.Parse("1:00 PM"),
                        EndTime = TimeOnly.Parse("2:15 PM"),
                        CourseNumber = "3100"
                    },
                    new Course
                    {
                        UserId = 1,
                        CourseName = "CS Web Development 4200",
                        Capacity = 35,
                        MeetingLocation = "Norad Room 226",
                        MeetingDays = "TTh",
                        StartTime = TimeOnly.Parse("3:30 PM"),
                        EndTime = TimeOnly.Parse("4:45 PM"),
                        CourseNumber = "4200"
                    },
                    new Course
                    {
                        UserId = 3,
                        CourseName = "PE Swim I 2300",
                        Capacity = 20,
                        MeetingLocation = "Swensen Pool",
                        MeetingDays = "MW",
                        StartTime = TimeOnly.Parse("1:30 PM"),
                        EndTime = TimeOnly.Parse("2:20 PM"),
                        CourseNumber = "2300"
                    }

                );
                context.SaveChanges();
            }

            // Look for any Regestration.
            if (!context.Registration.Any())
            {
                context.Registration.AddRange(
                    new Registration
                    {
                        courseId = 1,
                        userId = 2,
                        RegistrationDate = DateTime.Parse("2025-2-14"),
                    },

                    new Registration
                    {
                        courseId = 3,
                        userId = 2,
                        RegistrationDate = DateTime.Parse("2021-9-01"),
                    },

                    new Registration
                    {
                        courseId = 1,
                        userId = 4,
                        RegistrationDate = DateTime.Parse("2025-2-14"),
                    },

                    new Registration
                    {
                        courseId = 5,
                        userId = 4,
                        RegistrationDate = DateTime.Parse("2021-9-01"),
                    },

                    new Registration
                    {
                        courseId = 2,
                        userId = 4,
                        RegistrationDate = DateTime.Parse("2021-9-01"),
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
