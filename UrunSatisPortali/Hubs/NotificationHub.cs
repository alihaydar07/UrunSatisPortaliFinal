using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using UrunSatisPortali.Helpers;

namespace UrunSatisPortali.Hubs
{
    // SignalR Hub'ı: tarayıcılar "/hubs/notification" adresine bağlanır.
    //  - Admin/Personel bağlantıları "Yonetim" grubuna eklenir -> panel bildirimleri bu gruba gider.
    //  - Üyelere Clients.User(id) ile kişisel bildirim (sipariş durumu vb.) gönderilir.
    //  - Bağlı tüm tarayıcılar sayılarak "sitede şu an kaç kişi var" bilgisi canlı tutulur.
    public class NotificationHub : Hub
    {
        public const string ManagersGroup = "Yonetim";

        // ConnectionId -> UserId (giriş yapmamış ziyaretçi için 0)
        private static readonly ConcurrentDictionary<string, int> Connections = new();

        public static int OnlineVisitorCount => Connections.Count;
        public static int OnlineMemberCount => Connections.Values.Where(id => id > 0).Distinct().Count();

        public override async Task OnConnectedAsync()
        {
            var user = Context.User;
            var userId = user?.Identity?.IsAuthenticated == true ? user.GetUserId() : 0;
            Connections[Context.ConnectionId] = userId;

            if (user != null && user.IsManager())
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, ManagersGroup);
            }

            await BroadcastOnlineCount();
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            Connections.TryRemove(Context.ConnectionId, out _);
            await BroadcastOnlineCount();
            await base.OnDisconnectedAsync(exception);
        }

        private Task BroadcastOnlineCount()
        {
            return Clients.Group(ManagersGroup).SendAsync("OnlineCount", new
            {
                visitors = OnlineVisitorCount,
                members = OnlineMemberCount
            });
        }
    }
}
