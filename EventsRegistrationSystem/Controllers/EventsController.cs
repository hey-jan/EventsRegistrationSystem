using EventsRegistrationSystem.Data;
using EventsRegistrationSystem.Infrastructure;
using EventsRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventsRegistrationSystem.Controllers
{
    public class EventsController(ApplicationDbContext context) : Controller
    {
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var query = context.Event.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e =>
                    e.evName.Contains(searchTerm) ||
                    e.evVenue.Contains(searchTerm) ||
                    e.evCode.ToString().Contains(searchTerm));
            }

            ViewBag.SearchTerm = searchTerm;
            return View(await query.OrderBy(e => e.evDate).ToListAsync());
        }

        public IActionResult Create()
        {
            return View(new Event { evDate = DateOnly.FromDateTime(DateTime.Today) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event model)
        {
            if (await context.Event.AnyAsync(e => e.evCode == model.evCode))
            {
                ModelState.AddModelError(nameof(model.evCode), "Event code already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                context.Event.Add(model);
                await context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Event saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex) when (DbUpdateExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                ModelState.AddModelError(nameof(model.evCode), "Event code already exists.");
                return View(model);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Unable to save the event record. Please check the values and try again.");
                return View(model);
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var eventRecord = await context.Event
                .Include(e => e.Participants)
                .FirstOrDefaultAsync(e => e.evCode == id);

            if (eventRecord is null)
            {
                return NotFound();
            }

            return View(eventRecord);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var eventRecord = await context.Event.FindAsync(id);
            if (eventRecord is null)
            {
                return NotFound();
            }

            return View(eventRecord);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event model)
        {
            if (id != model.evCode)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                context.Update(model);
                await context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Event updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Unable to update the event record. Please check the values and try again.");
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var eventRecord = await context.Event.FirstOrDefaultAsync(e => e.evCode == id);
            if (eventRecord is null)
            {
                return NotFound();
            }

            return View(eventRecord);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventRecord = await context.Event
                .Include(e => e.Participants)
                .FirstOrDefaultAsync(e => e.evCode == id);

            if (eventRecord is null)
            {
                TempData["ErrorMessage"] = "Event record was not found.";
                return RedirectToAction(nameof(Index));
            }

            if (eventRecord.Participants.Any())
            {
                TempData["ErrorMessage"] = "This event cannot be deleted because participants are still linked to it.";
                return RedirectToAction(nameof(Index));
            }

            context.Event.Remove(eventRecord);
            await context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Event deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
