using _01_07_2025_tutorial_razor_pages.Models;
using _01_07_2025_tutorial_razor_pages.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _01_07_2025_tutorial_razor_pages.Pages.Users
{

    public class Event
    {
        public string title { get; set; }
        public string start { get; set; }
        public string end { get; set; }
        public string color { get; set; } 

    };
    public class CalendarModel : PageModel
    {
        private readonly IUserContext UserContext; // injection stuff to query the database

        private readonly _01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext _context;
        public CalendarModel(_01_07_2025_tutorial_razor_pages.Data._01_07_2025_tutorial_razor_pagesContext context, IUserContext _userContext)
        {
            _context = context;
            UserContext = _userContext;
        }
        public User User { get; set; } = default!;

        public List<Event> events { get; set; }

        public List<Course> Courses { get; set; } = new();
        public async Task<IActionResult> OnGetAsync()
        {
            var id = UserContext.UserId;
            if (!UserContext.IsAuthenticated) // if you got a the user id some way other then login or havent logded in.
            {
                return RedirectToPage("/Users/Login"); // go to login
            }

            // get user
            User = UserContext.CurrentUser;


            // get courses from database

            // are they an instructor or a student?
            if (User.IsInstructor == true)
            {
                //var Courses = await _context.Course.Where(c => c.UserId == User.Id).ToListAsync();
                // this line is borrowed from whomever wrote the Home.cshtml.cs
                /*Courses = await (
                        from c
                        in _context.Course
                        where c.UserId == User.Id
                        select c
                        ).ToListAsync(); */
                Courses = await _context.Course.Where(c => c.UserId == User.Id).ToListAsync();
            }

            else {

                Courses = await (
                           from c in _context.Course
                           join r in _context.Registration
                           on c.Id equals r.courseId
                           where r.userId == User.Id
                           select c
                           ).ToListAsync();
            }
            // else assume they are a student: userid -> registration -> course


            

            




            // create the events thing
            events = new List<Event>();

            // get semester days of week
            //var semEvents = _context.Course.Where(c => c.UserId == User.Id).ToList();
            //List<string> semDates = new List<string>();

            
            
            /*
            var Courses = await from c in _context.Course
                                join r in _context.Registration
                                on c.Id equals r.courseId
                                where r.userId == user.Id
                                select c
                ).ToListAsync();*/


            // take every date from semEvents and put them in a list of type string
            //foreach (Course c in semEvents)
            //{
            //    semDates.Add(c.MeetingDays);
            //}

            // semester start and end as datetime
            DateTime startDate = new DateTime(2026, 1, 5);
            DateTime endDate = new DateTime(2026, 4, 26);
            string weekDate;
            //string MeetDays = 


            // query the database for all info
            // per course in the system (in the case of admin this will be two)

            for (DateTime date = startDate.Date; date.Date <= endDate.Date; date = date.AddDays(1))
            {
                // iterate through one week at a time
                //System.Diagnostics.Debug.WriteLine(date.DayOfWeek);
                //weekDate = date.DayOfWeek.ToString().Substring(0, 1);

                // find the days of that week that match (in the case of one of the courses, M/W
                // if weekDate matches one of the letters from DaysOfWeek, make a new event with that datetime
                string currentDayLetter = GetDayLetter(date.DayOfWeek);
                // options: U/M/T/W/R/F/S

                foreach (var c in Courses)
                {
                    if (c.MeetingDays.Contains(currentDayLetter)) {
                        // make an event on the calendar
                        string justDate = date.ToString("yyyy-MM-dd");
                        
                        
                        Event e = new Event();
                        //e.daysOfWeek = ParseDaysOfWeek(c.MeetingDays);
                        e.title = c.CourseName;
                        e.start = justDate + "T" + c.StartTime.ToString("HH:mm:ss");
                        e.end = justDate + "T" + c.EndTime.ToString("HH:mm:ss");
                        //e.color = "#0D6EFD";
                        //e.start = "2026-03-30T" + c.StartTime.ToString("HH:mm:ss");
                        //e.end = "2026-03-30T" + c.EndTime.ToString("HH:mm:ss");

                        events.Add(e);
                        

                    }
                }

                
            }

            //foreach (Course c in events2)
            //{

            //}

            System.Diagnostics.Debug.WriteLine(events);







            // now do this again for ASSIGNMENTS

            // since we have the days, all we have to do is create events with the due date + due time



            var courseIds = Courses.Select(c => c.Id).ToList();

            // 2. Get all assignments that belong to any of those courses
            var Assignments = await _context.Assignment.Where(a => courseIds.Contains(a.CourseId)).ToListAsync();

            foreach (var a in Assignments)
            {
                var studentCourse = Courses.FirstOrDefault(c => c.Id == a.CourseId);

                Event e = new Event();
                //e.daysOfWeek = ParseDaysOfWeek(c.MeetingDays);
                e.title = studentCourse.CourseName + " - " + a.Title;
                e.start = a.DueDate.ToString("yyyy-MM-dd") + "T" + a.DueTime.ToString("HH:mm:ss");
                e.end = a.DueDate.ToString("yyyy-MM-dd") + "T" + a.DueTime.AddMinutes(30).ToString("HH:mm:ss");
                e.color = "#f16357";
                //e.start = "2026-03-30T" + c.StartTime.ToString("HH:mm:ss");
                //e.end = "2026-03-30T" + c.EndTime.ToString("HH:mm:ss");

                events.Add(e);



            }








            /*
            events = _context.Course.Where(c => c.UserId == User.Id) // get courses for the user
                .Select(c => new Event
                {
                    title = c.CourseName,
                    daysOfWeek = ParseDaysOfWeek(c.MeetingDays),
                    startTime = c.StartTime.ToString("HH:mm:ss"),
                    endTime = c.EndTime.ToString("HH:mm:ss"),
                    //startRecur = "2026-01-05",
                    //endRecur = "2026-04-25"

                    //start = "2026-02-17T" + c.StartTime.ToString("HH:mm:ss"), //.ToString("yyyy-MM-dd"), 
                    //end = "2026-02-17T" + c.EndTime.ToString("HH:mm:ss")
                    //daysOfWeek = new[] {c.MeetingDays}
                    // start = c.StartDate.ToString("yyyy-MM-dd") + "T" + c.StartTime.ToString("HH:mm:ss"), // combine date and time for full calendar
                }).ToList();
            */
            // slap the recurring dates on here

            //foreach (var e in events)
            //{
            //    e.startRecur = "2026-01-05";
            //    e.endRecur = "2026-04-25";
            //}


            System.Diagnostics.Debug.WriteLine(events);

            if (User is not null)
            {
                return Page(); //continue on to page
            }

            return NotFound();
        }


        private int[] ParseDaysOfWeek(string dayOfWeek)
        {

            // if it's garbage or empty, just assign it Saturday
            if (string.IsNullOrWhiteSpace(dayOfWeek))
            {
                return new[] { 6 };
            }

            string cleaned = dayOfWeek.Trim();
            
            List<int> days = new List<int>();

            // if it's not that, check if it has M T W R F or S
            if (dayOfWeek.Contains("M"))
            {
                days.Add(1);
            }

            if (dayOfWeek.Contains("T"))
            {
                days.Add(2);
            }

            if (dayOfWeek.Contains("W"))
            {
                days.Add(3);
            }

            if (dayOfWeek.Contains("R"))
            {
                days.Add(4);
            }

            if (dayOfWeek.Contains("F"))
            {
                days.Add(5);
            }

            if (dayOfWeek.Contains("S"))
            {
                days.Add(6);
            }
            
            if (dayOfWeek.Contains("U"))
            {
                days.Add(0);
            }

            return days.ToArray();
            

        }

        private string GetDayLetter(DayOfWeek day)
        {
            return day switch
            {
                DayOfWeek.Sunday => "U",
                DayOfWeek.Monday => "M",
                DayOfWeek.Tuesday => "T",
                DayOfWeek.Wednesday => "W",
                DayOfWeek.Thursday => "R",
                DayOfWeek.Friday => "F",
                DayOfWeek.Saturday => "S",
                _ => ""
            };
        }
    }
}