using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using OBS_App.Models;
using OBS_App.ViewsModel;

namespace OBS_App.Areas.Ogrenci.Controllers
{
    [Authorize(Roles = "Ogrenci")]
    public abstract class BaseController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IdentityDataContext _context;

        public BaseController(UserManager<AppUser> userManager, IdentityDataContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            await next();

            var kullanıcı = await _userManager.GetUserAsync(User);
            if (kullanıcı == null)
            {
                return;
            }

            var ogrenci = await _context.Ogrenciler.FirstOrDefaultAsync(d => d.OgrenciEposta == kullanıcı.Email);
            if (ogrenci == null)
            {
                return;
            }

            ViewBag.Fotograf = ogrenci.OgrenciFotograf;
            ViewBag.AdSoyad = ogrenci.OgrenciAdSoyad;
            ViewBag.LayoutViewModel = new LayoutViewModel
            {
                ImagePath = ogrenci.OgrenciFotograf
            };
        }
    }
}
