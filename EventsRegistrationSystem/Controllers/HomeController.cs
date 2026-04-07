using EventsRegistrationSystem.Data;
using EventsRegistrationSystem.Models;
using EventsRegistrationSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EventsRegistrationSystem.Controllers
{
    public class HomeController(ApplicationDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var model = new HomeDashboardViewModel
            {
                EventsCount = await context.Event.CountAsync(),
                ParticipantsCount = await context.Participants.CountAsync(),
                RegistrationsCount = await context.Registration.CountAsync()
            };

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
