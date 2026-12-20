using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Repositories
{
    public class OrderRepository : GenericRepository<Order>
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }

        public List<Order> GetListWithUser(OrderStatus? status = null)
        {
            var query = _dbSet.Include(o => o.AppUser).AsQueryable();
            if (status.HasValue)
                query = query.Where(o => o.Status == status.Value);
            return query.OrderByDescending(o => o.CreatedDate).ToList();
        }

        public Order? GetDetail(int id)
        {
            return _dbSet.Include(o => o.AppUser)
                         .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                         .FirstOrDefault(o => o.Id == id);
        }

        public List<Order> GetByUser(int userId)
        {
            return _dbSet.Include(o => o.OrderItems)
                         .Where(o => o.AppUserId == userId)
                         .OrderByDescending(o => o.CreatedDate)
                         .ToList();
        }

        public List<Order> GetLatest(int count)
        {
            return _dbSet.Include(o => o.AppUser)
                         .OrderByDescending(o => o.CreatedDate)
                         .Take(count).ToList();
        }

        // Son N günün günlük satış toplamları (grafik için). Satış olmayan günler 0 döner.
        public List<(DateTime Day, decimal Total, int Count)> GetDailySales(int days)
        {
            var start = DateTime.Today.AddDays(-(days - 1));
            var data = _dbSet.Where(o => o.CreatedDate >= start && o.Status != OrderStatus.IptalEdildi)
                             .GroupBy(o => o.CreatedDate.Date)
                             .Select(g => new { Day = g.Key, Total = g.Sum(o => o.TotalAmount), Count = g.Count() })
                             .ToList();

            var result = new List<(DateTime, decimal, int)>();
            for (int i = 0; i < days; i++)
            {
                var day = start.AddDays(i);
                var item = data.FirstOrDefault(d => d.Day == day);
                result.Add((day, item?.Total ?? 0, item?.Count ?? 0));
            }
            return result;
        }

        // Duruma göre sipariş sayıları (dashboard grafiği için)
        public Dictionary<OrderStatus, int> GetStatusCounts()
        {
            var counts = _dbSet.GroupBy(o => o.Status)
                               .Select(g => new { Status = g.Key, Count = g.Count() })
                               .ToList();
            return Enum.GetValues<OrderStatus>()
                       .ToDictionary(s => s, s => counts.FirstOrDefault(c => c.Status == s)?.Count ?? 0);
        }

        public decimal GetTodayRevenue()
        {
            var today = DateTime.Today;
            return _dbSet.Where(o => o.CreatedDate >= today && o.Status != OrderStatus.IptalEdildi)
                         .Sum(o => (decimal?)o.TotalAmount) ?? 0;
        }

        public decimal GetTotalRevenue()
        {
            return _dbSet.Where(o => o.Status != OrderStatus.IptalEdildi)
                         .Sum(o => (decimal?)o.TotalAmount) ?? 0;
        }

        // Sepetten sipariş oluşturur, stokları düşer ve sepeti temizler (tek transaction)
        public Order CreateFromCart(int userId, List<CartItem> cartItems, decimal total,
                                    string receiverName, string phone, string address, string? note)
        {
            using var transaction = _context.Database.BeginTransaction();

            var order = new Order
            {
                AppUserId = userId,
                OrderNumber = "SP" + DateTime.Now.ToString("yyMMddHHmmss") + Random.Shared.Next(10, 99),
                ReceiverName = receiverName,
                Phone = phone,
                ShippingAddress = address,
                Note = note,
                TotalAmount = total,
                Status = OrderStatus.Beklemede,
                CreatedDate = DateTime.Now
            };

            foreach (var item in cartItems)
            {
                var product = _context.Products.Find(item.ProductId)!;
                product.Stock -= item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    CreatedDate = DateTime.Now
                });
            }

            _dbSet.Add(order);
            _context.CartItems.RemoveRange(_context.CartItems.Where(c => c.AppUserId == userId));
            _context.SaveChanges();
            transaction.Commit();

            return order;
        }

        // İptal edilen siparişin ürünlerini stoğa geri ekler
        public void ChangeStatus(Order order, OrderStatus newStatus)
        {
            if (order.Status != OrderStatus.IptalEdildi && newStatus == OrderStatus.IptalEdildi)
            {
                foreach (var item in _context.OrderItems.Where(oi => oi.OrderId == order.Id).ToList())
                {
                    var product = _context.Products.Find(item.ProductId);
                    if (product != null) product.Stock += item.Quantity;
                }
            }
            else if (order.Status == OrderStatus.IptalEdildi && newStatus != OrderStatus.IptalEdildi)
            {
                foreach (var item in _context.OrderItems.Where(oi => oi.OrderId == order.Id).ToList())
                {
                    var product = _context.Products.Find(item.ProductId);
                    if (product != null) product.Stock -= item.Quantity;
                }
            }

            order.Status = newStatus;
            order.UpdatedDate = DateTime.Now;
            _context.SaveChanges();
        }
    }
}
