using EventsRegistrationSystem.Data;
using EventsRegistrationSystem.Infrastructure;
using EventsRegistrationSystem.Models;
using EventsRegistrationSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventsRegistrationSystem.Controllers
{
    public class RegistrationsController(ApplicationDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var records = await context.Registration
                .Include(r => r.Participant)
                .ThenInclude(p => p!.Event)
                .OrderByDescending(r => r.regDate)
                .ThenByDescending(r => r.regCode)
                .ToListAsync();

            return View(records);
        }

        public async Task<IActionResult> Create()
        {
            var model = new RegistrationFormViewModel
            {
                regDate = DateOnly.FromDateTime(DateTime.Today)
            };

            await LoadParticipantsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegistrationFormViewModel model)
        {
            if (await context.Registration.AnyAsync(r => r.regCode == model.regCode))
            {
                ModelState.AddModelError(nameof(model.regCode), "Registration code already exists.");
            }

            var registration = await BuildRegistrationAsync(model);
            if (registration is null)
            {
                await LoadParticipantsAsync(model);
                return View(model);
            }

            try
            {
                context.Registration.Add(registration);
                await context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Registration saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex) when (DbUpdateExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                ModelState.AddModelError(nameof(model.regCode), "Registration code already exists.");
                await LoadParticipantsAsync(model);
                return View(model);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Unable to save the registration record. Please check the values and try again.");
                await LoadParticipantsAsync(model);
                return View(model);
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var registration = await context.Registration
                .Include(r => r.Participant)
                .ThenInclude(p => p!.Event)
                .FirstOrDefaultAsync(r => r.regCode == id);

            if (registration is null)
            {
                return NotFound();
            }

            return View(registration);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var registration = await context.Registration.FindAsync(id);
            if (registration is null)
            {
                return NotFound();
            }

            var model = new RegistrationFormViewModel
            {
                regCode = registration.regCode,
                partID = registration.partID,
                regDate = registration.regDate,
                regPMode = registration.regPMode,
                regFeePaid = registration.regFeePaid
            };

            await LoadParticipantsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RegistrationFormViewModel model)
        {
            if (id != model.regCode)
            {
                return NotFound();
            }

            var existing = await context.Registration.FindAsync(id);
            if (existing is null)
            {
                return NotFound();
            }

            var updated = await BuildRegistrationAsync(model);
            if (updated is null)
            {
                await LoadParticipantsAsync(model);
                return View(model);
            }

            existing.partID = updated.partID;
            existing.regDate = updated.regDate;
            existing.regPMode = updated.regPMode;
            existing.regFeePaid = updated.regFeePaid;

            try
            {
                await context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Registration updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Unable to update the registration record. Please check the values and try again.");
                await LoadParticipantsAsync(model);
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var registration = await context.Registration
                .Include(r => r.Participant)
                .ThenInclude(p => p!.Event)
                .FirstOrDefaultAsync(r => r.regCode == id);

            if (registration is null)
            {
                return NotFound();
            }

            return View(registration);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var registration = await context.Registration.FindAsync(id);
            if (registration is null)
            {
                TempData["ErrorMessage"] = "Registration record was not found.";
                return RedirectToAction(nameof(Index));
            }

            context.Registration.Remove(registration);
            await context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Registration deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<Registration?> BuildRegistrationAsync(RegistrationFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return null;
            }

            var participant = await context.Participants
                .Include(p => p.Event)
                .FirstOrDefaultAsync(p => p.partID == model.partID);

            if (participant?.Event is null)
            {
                ModelState.AddModelError(nameof(model.partID), "Select a valid participant.");
                return null;
            }

            model.regFeePaid = decimal.Round(participant.Event.evFee - (participant.Event.evFee * participant.partDRate), 2);

            return new Registration
            {
                regCode = model.regCode,
                partID = participant.partID,
                regDate = model.regDate!.Value,
                regPMode = model.regPMode,
                regFeePaid = model.regFeePaid
            };
        }

        private async Task LoadParticipantsAsync(RegistrationFormViewModel model)
        {
            model.Participants = await context.Participants
                .Include(p => p.Event)
                .OrderBy(p => p.partLName)
                .ThenBy(p => p.partFName)
                .Select(p => new SelectListItem
                {
                    Value = p.partID.ToString(),
                    Text = $"{p.partFName} {p.partLName} - {p.Event!.evName}",
                    Selected = model.partID == p.partID
                })
                .ToListAsync();
        }
    }
}
