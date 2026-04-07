using EventsRegistrationSystem.Data;
using EventsRegistrationSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventsRegistrationSystem.Controllers
{
    public class MonitoringController(ApplicationDbContext context) : Controller
    {
        public async Task<IActionResult> Index(string? eventName)
        {
            var query = context.Registration
                .Include(r => r.Participant)
                .ThenInclude(p => p!.Event)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(eventName))
            {
                query = query.Where(r => r.Participant!.Event!.evName.Contains(eventName));
            }

            var records = await query
                .OrderBy(r => r.Participant!.Event!.evName)
                .ThenByDescending(r => r.regDate)
                .Select(r => new MonitoringRecordViewModel
                {
                    EventName = r.Participant!.Event!.evName,
                    ParticipantName = r.Participant.partFName + " " + r.Participant.partLName,
                    RegistrationDate = r.regDate,
                    FeePaid = r.regFeePaid
                })
                .ToListAsync();

            var summary = await query
                .Select(r => new
                {
                    EventFee = r.Participant!.Event!.evFee,
                    FeePaid = r.regFeePaid
                })
                .ToListAsync();

            var model = new MonitoringViewModel
            {
                EventName = eventName,
                Records = records,
                RecordCount = summary.Count,
                TotalFeesPaid = summary.Sum(x => x.FeePaid),
                TotalDiscounts = summary.Sum(x => x.EventFee) - summary.Sum(x => x.FeePaid)
            };

            return View(model);
        }
    }
}
