using CLA_CastingWeb.Data;
using CLA_CastingWeb.Enums;
using CLA_CastingWeb.Models;
using CLA_CastingWeb.ViewModels;
using CLA_CastingWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CLA_CastingWeb.Controllers
{
    [Authorize(Roles = "Actor")]
    public class ActorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly FileUploadService _fileUploadService;

        public ActorController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            FileUploadService fileUploadService)
        {
            _context = context;
            _userManager = userManager;
            _fileUploadService = fileUploadService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);

            var profile = await _context.ActorProfiles
                .FirstOrDefaultAsync(a => a.UserId == userId);

            ViewBag.HasProfile = profile != null;
            ViewBag.ProfileStatus = profile?.EstadoActor.ToString() ?? "Sin perfil";
            ViewBag.AirtableCompletado = profile?.AirtableCompletado ?? false;
            ViewBag.ActorActivo = profile?.Activo ?? true;

            if (profile != null)
            {
                ViewBag.TotalPostulaciones = await _context.CastingApplications
                    .CountAsync(a => a.ActorProfileId == profile.Id);

                ViewBag.PostulacionesPendientes = await _context.CastingApplications
                    .CountAsync(a => a.ActorProfileId == profile.Id && a.Estado == CLA_CastingWeb.Enums.ApplicationStatus.Pendiente);

                ViewBag.PostulacionesAceptadas = await _context.CastingApplications
                    .CountAsync(a => a.ActorProfileId == profile.Id && a.Estado == CLA_CastingWeb.Enums.ApplicationStatus.Aceptada);

                ViewBag.PostulacionesRechazadas = await _context.CastingApplications
                    .CountAsync(a => a.ActorProfileId == profile.Id && a.Estado == CLA_CastingWeb.Enums.ApplicationStatus.Rechazada);
            }
            else
            {
                ViewBag.TotalPostulaciones = 0;
                ViewBag.PostulacionesPendientes = 0;
                ViewBag.PostulacionesAceptadas = 0;
                ViewBag.PostulacionesRechazadas = 0;
            }

            return View(profile);
        }

        public async Task<IActionResult> Profile()
        {
            var userId = _userManager.GetUserId(User);

            var profile = await _context.ActorProfiles
                .FirstOrDefaultAsync(a => a.UserId == userId);

            if (profile == null)
            {
                TempData["InfoMessage"] = "Primero debes completar tu perfil de actor.";
                return RedirectToAction(nameof(EditProfile));
            }

            return View(profile);
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userId = _userManager.GetUserId(User);
            var currentUser = await _userManager.GetUserAsync(User);

            var profile = await _context.ActorProfiles
                .FirstOrDefaultAsync(a => a.UserId == userId);

            if (profile == null)
            {
                var newModel = new ActorProfileViewModel
                {
                    Correo = currentUser?.Email ?? string.Empty,
                    FechaNacimiento = DateTime.Today.AddYears(-18)
                };

                return View(newModel);
            }

            var model = new ActorProfileViewModel
            {
                Id = profile.Id,
                NombreCompleto = profile.NombreCompleto,
                Edad = profile.Edad,
                FechaNacimiento = profile.FechaNacimiento,
                Telefono = profile.Telefono,
                Correo = profile.Correo,
                Ciudad = profile.Ciudad,
                Estado = profile.Estado,
                Estatura = profile.Estatura,
                Complexion = profile.Complexion,
                ColorOjos = profile.ColorOjos,
                ColorCabello = profile.ColorCabello,
                TieneExperiencia = profile.TieneExperiencia,
                DescripcionExperiencia = profile.DescripcionExperiencia,
                Habilidades = profile.Habilidades,
                RedesSociales = profile.RedesSociales,
                DisponibilidadHorario = profile.DisponibilidadHorario,
                SabeConducirAuto = profile.SabeConducirAuto,
                SabeConducirMoto = profile.SabeConducirMoto,
                SabeAndarBici = profile.SabeAndarBici,
                SabeUsarPatines = profile.SabeUsarPatines,
                AceptaEscenasBeso = profile.AceptaEscenasBeso,
                FotoRostroUrl = profile.FotoRostroUrl,
                FotoCuerpoUrl = profile.FotoCuerpoUrl,
                VideoPresentacionUrl = profile.VideoPresentacionUrl,
                CvArtisticoUrl = profile.CvArtisticoUrl,
                AirtableCompletado = profile.AirtableCompletado
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(ActorProfileViewModel model)
        {
            if (model.FechaNacimiento > DateTime.Today)
            {
                ModelState.AddModelError("FechaNacimiento", "La fecha de nacimiento no puede ser futura.");
            }

            var edadCalculada = DateTime.Today.Year - model.FechaNacimiento.Year;

            if (model.FechaNacimiento.Date > DateTime.Today.AddYears(-edadCalculada))
            {
                edadCalculada--;
            }

            if (Math.Abs(edadCalculada - model.Edad) > 1)
            {
                ModelState.AddModelError("Edad", "La edad no coincide con la fecha de nacimiento ingresada.");
            }

            if (model.Edad < 18)
            {
                ModelState.AddModelError("Edad", "Para registrarte como actor debes tener al menos 18 años, salvo autorización de producción.");
            }

            bool IsValidUrl(string? url)
            {
                if (string.IsNullOrWhiteSpace(url))
                {
                    return true;
                }

                return Uri.TryCreate(url, UriKind.Absolute, out var result)
                       && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
            }

            if (!IsValidUrl(model.FotoRostroUrl))
            {
                ModelState.AddModelError("FotoRostroUrl", "Ingresa un enlace válido para la foto de rostro.");
            }

            if (!IsValidUrl(model.FotoCuerpoUrl))
            {
                ModelState.AddModelError("FotoCuerpoUrl", "Ingresa un enlace válido para la foto de cuerpo completo.");
            }

            if (!IsValidUrl(model.VideoPresentacionUrl))
            {
                ModelState.AddModelError("VideoPresentacionUrl", "Ingresa un enlace válido para el video de presentación.");
            }

            if (!IsValidUrl(model.CvArtisticoUrl))
            {
                ModelState.AddModelError("CvArtisticoUrl", "Ingresa un enlace válido para el CV artístico.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);

            var profile = await _context.ActorProfiles
                .FirstOrDefaultAsync(a => a.UserId == userId);


            if (profile == null)
            {
                profile = new ActorProfile
                {
                    UserId = userId,
                    FechaCreacion = DateTime.Now,
                    EstadoActor = ActorStatus.Activo,
                    Activo = true
                };

                _context.ActorProfiles.Add(profile);
            }

            try
            {
                var newFotoRostroUrl = await _fileUploadService.SaveImageAsync(
                    model.FotoRostroFile,
                    "uploads/actors/photos");

                if (!string.IsNullOrEmpty(newFotoRostroUrl))
                {
                    _fileUploadService.DeleteFileIfExists(profile.FotoRostroUrl);
                    profile.FotoRostroUrl = newFotoRostroUrl;
                }

                var newFotoCuerpoUrl = await _fileUploadService.SaveImageAsync(
                    model.FotoCuerpoFile,
                    "uploads/actors/photos");

                if (!string.IsNullOrEmpty(newFotoCuerpoUrl))
                {
                    _fileUploadService.DeleteFileIfExists(profile.FotoCuerpoUrl);
                    profile.FotoCuerpoUrl = newFotoCuerpoUrl;
                }

                var newCvUrl = await _fileUploadService.SavePdfAsync(
                    model.CvArtisticoFile,
                    "uploads/actors/cv");

                if (!string.IsNullOrEmpty(newCvUrl))
                {
                    _fileUploadService.DeleteFileIfExists(profile.CvArtisticoUrl);
                    profile.CvArtisticoUrl = newCvUrl;
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }

            profile.NombreCompleto = model.NombreCompleto;
            profile.Edad = model.Edad;
            profile.FechaNacimiento = model.FechaNacimiento;
            profile.Telefono = model.Telefono;
            profile.Correo = model.Correo;
            profile.Ciudad = model.Ciudad;
            profile.Estado = model.Estado;
            profile.Estatura = model.Estatura;
            profile.Complexion = model.Complexion;
            profile.ColorOjos = model.ColorOjos;
            profile.ColorCabello = model.ColorCabello;
            profile.TieneExperiencia = model.TieneExperiencia;
            profile.DescripcionExperiencia = model.DescripcionExperiencia;
            profile.Habilidades = model.Habilidades;
            profile.RedesSociales = model.RedesSociales;
            profile.DisponibilidadHorario = model.DisponibilidadHorario;
            profile.SabeConducirAuto = model.SabeConducirAuto;
            profile.SabeConducirMoto = model.SabeConducirMoto;
            profile.SabeAndarBici = model.SabeAndarBici;
            profile.SabeUsarPatines = model.SabeUsarPatines;
            profile.AceptaEscenasBeso = model.AceptaEscenasBeso;
            if (!string.IsNullOrWhiteSpace(model.FotoRostroUrl))
            {
                profile.FotoRostroUrl = model.FotoRostroUrl;
            }

            if (!string.IsNullOrWhiteSpace(model.FotoCuerpoUrl))
            {
                profile.FotoCuerpoUrl = model.FotoCuerpoUrl;
            }

            profile.VideoPresentacionUrl = model.VideoPresentacionUrl;

            if (!string.IsNullOrWhiteSpace(model.CvArtisticoUrl))
            {
                profile.CvArtisticoUrl = model.CvArtisticoUrl;
            }
            profile.AirtableCompletado = model.AirtableCompletado;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Tu perfil fue guardado correctamente.";

            return RedirectToAction(nameof(Profile));
        }
        public async Task<IActionResult> MyApplications()
        {
            var userId = _userManager.GetUserId(User);

            var actorProfile = await _context.ActorProfiles
                .FirstOrDefaultAsync(a => a.UserId == userId);

            if (actorProfile == null)
            {
                TempData["InfoMessage"] = "Primero debes completar tu perfil de actor.";
                return RedirectToAction(nameof(EditProfile));
            }

            var applications = await _context.CastingApplications
                .Include(a => a.CastingCall)
                .Where(a => a.ActorProfileId == actorProfile.Id)
                .OrderByDescending(a => a.FechaPostulacion)
                .ToListAsync();

            return View(applications);
        }

        public IActionResult IncompleteProfile()
        {
            return View();
        }

    }
}
