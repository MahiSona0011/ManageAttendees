using Microsoft.AspNetCore.Mvc;
using Assignment_1_Sample_Solution.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment_1_Sample_Solution.Controllers
{ public class EventController : Controller
    {
        // Simulated database
        private static List<Event> events = new List<Event>
        {
            new Event
            {
                Id = 1,
                Title = "Career Fair",
                Date = new DateTime(2026, 2, 1),
                Location = "Gym"
            },
            new Event
            {
                Id = 2,
                Title = "Tech Talk",
                Date = new DateTime(2026, 2, 8),
                Location = "Auditorium"
            },
            new Event
            {
                Id = 3,
                Title = "Hack Night",
                Date = new DateTime(2026, 2, 15),
                Location = "Library"
            }
        };

        public IActionResult Index()
        {
            return View(events);
        }
        public IActionResult Manage(int id)
        {
            var ev = events.FirstOrDefault(e => e.Id == id);

            if (ev == null)
            {
                return NotFound();
            }

            return View(ev);
        }

        [HttpPost]
        public IActionResult Register(int eventId, string name, string email)
        {
            var ev = events.FirstOrDefault(e => e.Id == eventId);

            if (ev == null)
            {
                return NotFound();
            }

            ev.Attendees.Add(new Attendee
            {
                Name = name,
                Email = email
            });

            TempData["Message"] = "Attendee registered!";

            return RedirectToAction("Manage", new { id = eventId });
        }

    }
}
