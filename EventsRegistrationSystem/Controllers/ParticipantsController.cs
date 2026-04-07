using EventsRegistrationSystem.Data;
using EventsRegistrationSystem.Infrastructure;
using EventsRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventsRegistrationSystem.Controllers
{
    public class ParticipantsController(ApplicationDbContext context) : Controller
    {
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var query = context.Participants
                .Include(p => p.Event)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p =>
                    p.partFName.Contains(searchTerm) ||
                    p.partLName.Contains(searchTerm) ||
                    p.partID.ToString().Contains(searchTerm) ||
                    p.Event!.evName.Contains(searchTerm));
            }

            ViewBag.SearchTerm = searchTerm;
            return View(await query.OrderBy(p => p.partLName).ThenBy(p => p.partFName).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await LoadEventsAsync();
            return View(new Participant());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Participant model)
        {
            if (await context.Participants.AnyAsync(p => p.partID == model.partID))
            {
                ModelState.AddModelError(nameof(model.partID), "Participant ID already exists.");
            }

            if (!await context.Event.AnyAsync(e => e.evCode == model.evCode))
            {
                ModelState.AddModelError(nameof(model.evCode), "Select a valid event.");
            }

            if (!ModelState.IsValid)
            {
                await LoadEventsAsync(model.evCode);
                return View(model);
            }

            try
            {
                context.Participants.Add(model);
                await context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Participant saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex) when (DbUpdateExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                ModelState.AddModelError(nameof(model.partID), "Participant ID already exists.");
                await LoadEventsAsync(model.evCode);
                return View(model);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Unable to save the participant record. Please check the values and try again.");
                await LoadEventsAsync(model.evCode);
                return View(model);
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var participant = await context.Participants
                .Include(p => p.Event)
                .Include(p => p.Registrations)
                .FirstOrDefaultAsync(p => p.partID == id);

            if (participant is null)
            {
                return NotFound();
            }

            return View(participant);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var participant = await context.Participants.FindAsync(id);
            if (participant is null)
            {
                return NotFound();
            }

            await LoadEventsAsync(participant.evCode);
            return View(participant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Participant model)
        {
            if (id != model.partID)
            {
                return NotFound();
            }

            if (!await context.Event.AnyAsync(e => e.evCode == model.evCode))
            {
                ModelState.AddModelError(nameof(model.evCode), "Select a valid event.");
            }

            if (!ModelState.IsValid)
            {
                await LoadEventsAsync(model.evCode);
                return View(model);
            }

            try
            {
                context.Update(model);
                await context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Participant updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Unable to update the participant record. Please check the values and try again.");
                await LoadEventsAsync(model.evCode);
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var participant = await context.Participants
                .Include(p => p.Event)
                .FirstOrDefaultAsync(p => p.partID == id);

            if (participant is null)
            {
                return NotFound();
            }

            return View(participant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var participant = await context.Participants
                .Include(p => p.Registrations)
                .FirstOrDefaultAsync(p => p.partID == id);

            if (participant is null)
            {
                TempData["ErrorMessage"] = "Participant record was not found.";
                return RedirectToAction(nameof(Index));
            }

            if (participant.Registrations.Any())
            {
                TempData["ErrorMessage"] = "This participant cannot be deleted because registration records still exist.";
                return RedirectToAction(nameof(Index));
            }

            context.Participants.Remove(participant);
            await context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Participant deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadEventsAsync(int? selectedEventCode = null)
        {
            ViewBag.EventOptions = await context.Event
                .OrderBy(e => e.evName)
                .Select(e => new SelectListItem
                {
                    Value = e.evCode.ToString(),
                    Text = $"{e.evName} ({e.evCode})",
                    Selected = selectedEventCode == e.evCode
                })
                .ToListAsync();
        }
    }
}
