using CLA_CastingWeb.Data;
using CLA_CastingWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CLA_CastingWeb.Enums;
using CLA_CastingWeb.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace CLA_CastingWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalCastings = await _context.CastingCalls.CountAsync();
            ViewBag.CastingsPublicados = await _context.CastingCalls.CountAsync(c => c.Publicado);
            ViewBag.TotalActores = await _context.ActorProfiles.CountAsync();
            ViewBag.ActoresActivos = await _context.ActorProfiles.CountAsync(a => a.Activo);
            ViewBag.TotalMensajes = await _context.ContactMessages.CountAsync();
            ViewBag.MensajesNoLeidos = await _context.ContactMessages.CountAsync(m => !m.Leido);
            ViewBag.TotalPostulaciones = await _context.CastingApplications.CountAsync();
            ViewBag.PostulacionesPendientes = await _context.CastingApplications.CountAsync(a => a.Estado == ApplicationStatus.Pendiente);

            var recentCastings = await _context.CastingCalls
                .OrderByDescending(c => c.FechaCreacion)
                .Take(5)
                .ToListAsync();

            return View(recentCastings);
        }

        public async Task<IActionResult> Castings(string? search, string? estado, string? publicado)
        {
            var query = _context.CastingCalls.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.Titulo.Contains(search) ||
                    (c.Capitulo != null && c.Capitulo.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<CLA_CastingWeb.Enums.CastingStatus>(estado, out var estadoCasting))
            {
                query = query.Where(c => c.EstadoCasting == estadoCasting);
            }

            if (!string.IsNullOrWhiteSpace(publicado))
            {
                if (publicado == "true")
                {
                    query = query.Where(c => c.Publicado);
                }
                else if (publicado == "false")
                {
                    query = query.Where(c => !c.Publicado);
                }
            }

            var castings = await query
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Estado = estado;
            ViewBag.Publicado = publicado;

            return View(castings);
        }

        [HttpGet]
        public IActionResult CreateCasting()
        {
            return View(new CastingCall());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCasting(CastingCall casting)
        {

            if (casting.FechaGrabacion != null &&
             casting.FechaLimitePostulacion != null &&
             casting.FechaLimitePostulacion > casting.FechaGrabacion)
            {
                ModelState.AddModelError("FechaLimitePostulacion", "La fecha límite de postulación no puede ser posterior a la fecha de grabación.");
            }

            if (!ModelState.IsValid)
            {
                return View(casting);
            }

            casting.FechaCreacion = DateTime.Now;

            _context.CastingCalls.Add(casting);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "El casting fue creado correctamente.";

            return RedirectToAction(nameof(Castings));
        }

        [HttpGet]
        public async Task<IActionResult> EditCasting(int id)
        {
            var casting = await _context.CastingCalls.FindAsync(id);

            if (casting == null)
            {
                return NotFound();
            }

            return View(casting);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCasting(int id, CastingCall casting)
        {
            if (id != casting.Id)
            {
                return NotFound();
            }

            if (casting.FechaGrabacion != null &&
             casting.FechaLimitePostulacion != null &&
             casting.FechaLimitePostulacion > casting.FechaGrabacion)
            {
                ModelState.AddModelError("FechaLimitePostulacion", "La fecha límite de postulación no puede ser posterior a la fecha de grabación.");
            }

            if (!ModelState.IsValid)
            {
                return View(casting);
            }

            var existingCasting = await _context.CastingCalls.FindAsync(id);

            if (existingCasting == null)
            {
                return NotFound();
            }

            existingCasting.Titulo = casting.Titulo;
            existingCasting.Descripcion = casting.Descripcion;
            existingCasting.Capitulo = casting.Capitulo;
            existingCasting.FechaGrabacion = casting.FechaGrabacion;
            existingCasting.LugarGrabacion = casting.LugarGrabacion;
            existingCasting.Requisitos = casting.Requisitos;
            existingCasting.PerfilBuscado = casting.PerfilBuscado;
            existingCasting.EdadMinima = casting.EdadMinima;
            existingCasting.EdadMaxima = casting.EdadMaxima;
            existingCasting.GeneroBuscado = casting.GeneroBuscado;
            existingCasting.FechaLimitePostulacion = casting.FechaLimitePostulacion;
            existingCasting.EstadoCasting = casting.EstadoCasting;
            existingCasting.Publicado = casting.Publicado;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "El casting fue actualizado correctamente.";

            return RedirectToAction(nameof(Castings));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCasting(int id)
        {
            var casting = await _context.CastingCalls.FindAsync(id);

            if (casting == null)
            {
                return NotFound();
            }

            _context.CastingCalls.Remove(casting);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "El casting fue eliminado correctamente.";

            return RedirectToAction(nameof(Castings));
        }

        public async Task<IActionResult> Actors(string? search, string? ciudad, string? activo, string? airtable)
        {
            var query = _context.ActorProfiles
                .Include(a => a.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a =>
                    a.NombreCompleto.Contains(search) ||
                    a.Correo.Contains(search) ||
                    a.Telefono.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(ciudad))
            {
                query = query.Where(a => a.Ciudad.Contains(ciudad));
            }

            if (!string.IsNullOrWhiteSpace(activo))
            {
                if (activo == "true")
                {
                    query = query.Where(a => a.Activo);
                }
                else if (activo == "false")
                {
                    query = query.Where(a => !a.Activo);
                }
            }

            if (!string.IsNullOrWhiteSpace(airtable))
            {
                if (airtable == "true")
                {
                    query = query.Where(a => a.AirtableCompletado);
                }
                else if (airtable == "false")
                {
                    query = query.Where(a => !a.AirtableCompletado);
                }
            }

            var actors = await query
                .OrderByDescending(a => a.FechaCreacion)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Ciudad = ciudad;
            ViewBag.Activo = activo;
            ViewBag.Airtable = airtable;

            return View(actors);
        }

        public async Task<IActionResult> ActorDetails(int id)
        {
            var actor = await _context.ActorProfiles
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor == null)
            {
                return NotFound();
            }

            return View(actor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActorStatus(int id)
        {
            var actor = await _context.ActorProfiles.FindAsync(id);

            if (actor == null)
            {
                return NotFound();
            }

            actor.Activo = !actor.Activo;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = actor.Activo
                ? "El actor fue activado correctamente."
                : "El actor fue desactivado correctamente.";

            return RedirectToAction(nameof(ActorDetails), new { id = actor.Id });
        }

        public async Task<IActionResult> Messages()
        {
            var messages = await _context.ContactMessages
                .OrderByDescending(m => m.FechaEnvio)
                .ToListAsync();

            return View(messages);
        }

        public async Task<IActionResult> MessageDetails(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);

            if (message == null)
            {
                return NotFound();
            }

            if (!message.Leido)
            {
                message.Leido = true;
                await _context.SaveChangesAsync();
            }

            return View(message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);

            if (message == null)
            {
                return NotFound();
            }

            _context.ContactMessages.Remove(message);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "El mensaje fue eliminado correctamente.";

            return RedirectToAction(nameof(Messages));
        }

        public async Task<IActionResult> Applications(string? search, string? estado)
        {
            var query = _context.CastingApplications
                .Include(a => a.CastingCall)
                .Include(a => a.ActorProfile)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a =>
                    (a.ActorProfile != null && a.ActorProfile.NombreCompleto.Contains(search)) ||
                    (a.CastingCall != null && a.CastingCall.Titulo.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<CLA_CastingWeb.Enums.ApplicationStatus>(estado, out var estadoAplicacion))
            {
                query = query.Where(a => a.Estado == estadoAplicacion);
            }

            var applications = await query
                .OrderByDescending(a => a.FechaPostulacion)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Estado = estado;

            return View(applications);
        }

        public async Task<IActionResult> ApplicationsByCasting(int id)
        {
            var casting = await _context.CastingCalls
                .FirstOrDefaultAsync(c => c.Id == id);

            if (casting == null)
            {
                return NotFound();
            }

            var applications = await _context.CastingApplications
                .Include(a => a.CastingCall)
                .Include(a => a.ActorProfile)
                .Where(a => a.CastingCallId == id)
                .OrderByDescending(a => a.FechaPostulacion)
                .ToListAsync();

            ViewBag.CastingTitle = casting.Titulo;

            return View("Applications", applications);
        }

        public async Task<IActionResult> ApplicationDetails(int id)
        {
            var application = await _context.CastingApplications
                .Include(a => a.CastingCall)
                .Include(a => a.ActorProfile)
                .ThenInclude(a => a.User)
                .Include(a => a.RevisadoPorAdmin)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
            {
                return NotFound();
            }

            return View(application);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewApplication(ReviewApplicationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "No se pudo actualizar la postulación. Revisa los datos.";
                return RedirectToAction(nameof(ApplicationDetails), new { id = model.ApplicationId });
            }

            var application = await _context.CastingApplications
                .FirstOrDefaultAsync(a => a.Id == model.ApplicationId);

            if (application == null)
            {
                return NotFound();
            }

            var adminId = _userManager.GetUserId(User);

            application.Estado = model.Estado;
            application.MensajeAdministrador = model.MensajeAdministrador;
            application.FechaRevision = DateTime.Now;
            application.RevisadoPorAdminId = adminId;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "La postulación fue actualizada correctamente.";

            return RedirectToAction(nameof(ApplicationDetails), new { id = application.Id });
        }

    }
}