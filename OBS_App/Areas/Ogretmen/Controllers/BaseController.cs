using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using OBS_App.Models;
using OBS_App.ViewsModel;

namespace OBS_App.Areas.Ogretmen.Controllers
{
    [Authorize(Roles = "Ogretmen")]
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
            var kullanıcı = await _userManager.GetUserAsync(User);
            if (kullanıcı != null)
            {
                var ogretmen = await _context.Ogretmenler.FirstOrDefaultAsync(d => d.OgretmenEposta == kullanıcı.Email);
                if (ogretmen != null)
                {
                    ViewBag.fotograf = ogretmen.OgretmenFotograf;
                    ViewBag.adsoyad = ogretmen.OgretmenAdSoyad;
                    ViewBag.Unvan = ogretmen.OgretmenUnvan;
                }
            }

            await next();
        }
    }
}
