using CLA_CastingWeb.Data;
using CLA_CastingWeb.Enums;
using CLA_CastingWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CLA_CastingWeb.Controllers
{
    public class CastingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CastingsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var castings = await _context.CastingCalls
                .Where(c => c.Publicado)
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync();

            return View(castings);
        }

        public async Task<IActionResult> Details(int id)
        {
            var casting = await _context.CastingCalls
                .FirstOrDefaultAsync(c => c.Id == id && c.Publicado);

            if (casting == null)
            {
                return NotFound();
            }

            ViewBag.HasApplied = false;
            ViewBag.CanApply = false;
            ViewBag.ApplicationStatus = null;

            if (User.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("Actor"))
            {
                var userId = _userManager.GetUserId(User);

                var actorProfile = await _context.ActorProfiles
                    .FirstOrDefaultAsync(a => a.UserId == userId);

                if (actorProfile != null && actorProfile.Activo)
                {
                    ViewBag.CanApply = true;

                    var existingApplication = await _context.CastingApplications
                        .FirstOrDefaultAsync(a =>
                            a.CastingCallId == id &&
                            a.ActorProfileId == actorProfile.Id);

                    if (existingApplication != null)
                    {
                        ViewBag.HasApplied = true;
                        ViewBag.ApplicationStatus = existingApplication.Estado.ToString();
                    }
                }
            }

            return View(casting);
        }

        [Authorize(Roles = "Actor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int id)
        {

            if (!User.IsInRole("Actor"))
            {
                TempData["ErrorMessage"] = "Solo los actores registrados pueden postularse a castings.";
                return RedirectToAction("Index", "Home");
            }

            var userId = _userManager.GetUserId(User);

            var actorProfile = await _context.ActorProfiles
                .FirstOrDefaultAsync(a => a.UserId == userId);

            if (actorProfile == null)
            {
                TempData["WarningMessage"] = "Antes de postularte debes completar tu perfil de actor.";
                return RedirectToAction("IncompleteProfile", "Actor");
            }

            if (!actorProfile.Activo)
            {
                TempData["ErrorMessage"] = "Tu perfil se encuentra inactivo. Contacta a producción para más información.";
                return RedirectToAction("Dashboard", "Actor");
            }

            var casting = await _context.CastingCalls
                .FirstOrDefaultAsync(c => c.Id == id && c.Publicado);

            if (casting == null)
            {
                return NotFound();
            }

            if (casting.EstadoCasting != CastingStatus.Abierto)
            {
                TempData["ErrorMessage"] = "Este casting no se encuentra abierto para postulaciones.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var alreadyApplied = await _context.CastingApplications
                .AnyAsync(a => a.CastingCallId == id && a.ActorProfileId == actorProfile.Id);

            if (alreadyApplied)
            {
                TempData["InfoMessage"] = "Ya te has postulado a este casting.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var application = new CastingApplication
            {
                CastingCallId = id,
                ActorProfileId = actorProfile.Id,
                Estado = ApplicationStatus.Pendiente,
                FechaPostulacion = DateTime.Now
            };

            _context.CastingApplications.Add(application);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Tu postulación fue enviada correctamente. Producción revisará tu perfil.";

            return RedirectToAction("MyApplications", "Actor");
        }
    }
}