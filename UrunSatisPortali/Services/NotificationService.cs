using Microsoft.AspNetCore.SignalR;
using UrunSatisPortali.Hubs;

namespace UrunSatisPortali.Services
{
    // Controller'ların SignalR üzerinden bildirim göndermesini sağlayan servis.
    // Hub dışından mesaj göndermek için IHubContext kullanılır.
    public class NotificationService
    {
        private readonly IHubContext<NotificationHub> _hub;

        public NotificationService(IHubContext<NotificationHub> hub)
        {
            _hub = hub;
        }

        // type: order | user | review | message | stock | info
        public Task NotifyManagersAsync(string type, string title, string message, string? url = null)
        {
            return _hub.Clients.Group(NotificationHub.ManagersGroup).SendAsync("ReceiveNotification", new
            {
                type,
                title,
                message,
                url,
                time = DateTime.Now.ToString("HH:mm")
            });
        }

        // Yönetim panelindeki sayaç ve grafiklerin kendini yenilemesini söyler
        public Task RefreshDashboardAsync()
        {
            return _hub.Clients.Group(NotificationHub.ManagersGroup).SendAsync("DashboardChanged");
        }

        // Belirli bir üyeye kişisel bildirim (ör: "Siparişiniz kargoya verildi")
        public Task NotifyUserAsync(int userId, string title, string message, string? url = null)
        {
            return _hub.Clients.User(userId.ToString()).SendAsync("ReceiveUserNotification", new
            {
                title,
                message,
                url,
                time = DateTime.Now.ToString("HH:mm")
            });
        }
    }
}
