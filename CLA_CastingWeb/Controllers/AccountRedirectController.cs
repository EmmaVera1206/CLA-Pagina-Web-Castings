using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CLA_CastingWeb.Controllers
{
    [Authorize]
    public class AccountRedirectController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public AccountRedirectController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            if (await _userManager.IsInRoleAsync(user, "Actor"))
            {
                return RedirectToAction("Dashboard", "Actor");
            }

            await _userManager.AddToRoleAsync(user, "Actor");

            return RedirectToAction("EditProfile", "Actor");
        }
    }
}