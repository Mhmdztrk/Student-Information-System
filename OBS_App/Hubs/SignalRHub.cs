using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using OBS_App.Data;
using OBS_App.Models;
using System.Security.Claims;

namespace OBS_App.Hubs
{
    [Authorize]
    public class SignalRHub : Hub
    {
        private readonly IdentityDataContext _context;
        public SignalRHub(IdentityDataContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Ogretmen")]
        public async Task DuyuruBildirim(string baslik, string duyuru)
        {
            await Clients.Others.SendAsync("Bildirim", baslik, duyuru);
        }

        public override async Task OnConnectedAsync()
        {
            var id = Context.ConnectionId;
            var email = Context.User?.FindFirst(ClaimTypes.Email)?.Value;
            if (!string.IsNullOrEmpty(email))
            {
                _context.Baglantılar.Add(new Baglantı
                {
                    connectionid = id,
                    eposta = email,
                });
                await _context.SaveChangesAsync();
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var email = Context.User?.FindFirst(ClaimTypes.Email)?.Value;
            if (!string.IsNullOrEmpty(email))
            {
                var user = _context.Baglantılar.Where(x => x.eposta == email).ToList();
                if (user.Any())
                {
                    _context.RemoveRange(user);
                    await _context.SaveChangesAsync();
                }
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
