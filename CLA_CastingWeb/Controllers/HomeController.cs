using CLA_CastingWeb.Data;
using CLA_CastingWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CLA_CastingWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var episodes = await _context.Episodes
                .Where(e => e.Publicado)
                .OrderByDescending(e => e.FechaPublicacion)
                .Take(3)
                .ToListAsync();

            var castings = await _context.CastingCalls
                .Where(c => c.Publicado)
                .OrderByDescending(c => c.FechaCreacion)
                .Take(3)
                .ToListAsync();

            ViewBag.Castings = castings;

            return View(episodes);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Participation()
        {
            return View();
        }

        public IActionResult Requirements()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View(new ContactMessage());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage contactMessage)
        {
            if (!ModelState.IsValid)
            {
                return View(contactMessage);
            }

            contactMessage.FechaEnvio = DateTime.Now;
            contactMessage.Leido = false;

            _context.ContactMessages.Add(contactMessage);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Tu mensaje fue enviado correctamente. Producción podrá revisar tu información.";

            return RedirectToAction(nameof(Contact));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}