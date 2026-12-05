// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// this is based on example code from https://fullcalendar.io/docs/initialize-globals and daygrid-view example

// calendar script: this may eventually move into its own javascript file

/*
document.addEventListener('DOMContentLoaded', function () {
    var endUserId = document.getElementById('userId').value; // get the user id from the hidden input field')

    // it's still not grabbing the data, so we're forcing everything else to wait for the data from the server

    if (endUserId) {
        var calendarEl = document.getElementById('calendar');
        var calendar = new FullCalendar.Calendar(calendarEl, {
            //initialDate: '2023-01-12',
            initialView: 'timeGridWeek',
            nowIndicator: true,
            headerToolbar: {
                left: 'prev,next today',
                center: 'title',
                right: 'dayGridMonth,timeGridWeek,timeGridDay,listWeek'
            },
            navLinks: true, // can click day/week names to navigate views
            editable: true,
            selectable: true,
            selectMirror: true,
            dayMaxEvents: true, // allow "more" link when too many events

            /* CALENDAR NOTES
            * events on the calendar are in JSON format.
            * below this note block I have commented out the list of sample events from fullcalendar.io's example for reference.
            * 
            * 
            * here are the fields we need to put due dates on the calendar:
            *   - title (use assignment title)
            *   - start (if using just date then this format: 2023-01-01, but if using a time do 2023-01-09T16:00:00)
            *   - url (POTENTIAL FUTURE ITEM, NOT FOR NOW. (point to assignment page if exists at some point)
            * 
            * 
            * Some TODOS:
            * Give a different color to each class.
            * Where will course title go?
            */

            // how will I pull events in?


            //events: '/Calendar?handler=Events&userId=' + endUserId,

            // SAMPLE EVENTS from fullcalendar.io's example, will be replaced with actual events from the database in the future
            /*
            events: [
            {
              title: 'All Day Event',
              start: '2026-02-23',
                },

            {
              groupId: 999,
              title: 'Repeating Event',
              start: '2026-02-16T16:00:00'
            },
            {
              groupId: 999,
              title: 'Repeating Event',
              start: '2026-02-17T16:00:00'
            },
            {
              title: 'Conference',
              start: '2026-02-18',
              end: '2026-02-19'
            },
            {
              title: 'Meeting',
              start: '2026-02-19T10:30:00',
              end: '2026-02-19T12:30:00'
            },
            {
              title: 'Lunch',
              start: '2026-02-17T12:00:00'
            },
            {
              title: 'Meeting',
              start: '2026-02-21T14:30:00'
            },
            {
              title: 'Happy Hour',
              start: '2026-02-21T17:30:00'
            },
            {
              title: 'Dinner',
              start: '2023-01-12T20:00:00'
            },
            {
              title: 'Birthday Party',
              start: '2023-01-13T07:00:00'
            },
            {
              title: 'Click for Google',
              url: 'http://google.com/',
              start: '2023-01-28'
            }
            ]
          

        });

        calendar.render();
    }

    else {
        console.error("Could not find the userId input element!");
    }
});

*/