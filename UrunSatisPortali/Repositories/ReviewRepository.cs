using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Repositories
{
    public class ReviewRepository : GenericRepository<Review>
    {
        public ReviewRepository(AppDbContext context) : base(context)
        {
        }

        // Admin listesi (approved: null = hepsi, true = onaylı, false = onay bekleyen)
        public List<Review> GetListWithDetails(bool? approved = null)
        {
            var query = _dbSet.Include(r => r.Product).Include(r => r.AppUser).AsQueryable();
            if (approved.HasValue)
                query = query.Where(r => r.IsApproved == approved.Value);
            return query.OrderByDescending(r => r.CreatedDate).ToList();
        }

        public bool HasUserReviewed(int userId, int productId)
        {
            return _dbSet.Any(r => r.AppUserId == userId && r.ProductId == productId);
        }

        // Kullanıcı bu ürünü teslim edilmiş bir siparişte satın almış mı?
        public bool HasUserPurchased(int userId, int productId)
        {
            return _context.OrderItems.Any(oi => oi.ProductId == productId
                                              && oi.Order!.AppUserId == userId
                                              && oi.Order.Status != OrderStatus.IptalEdildi);
        }
    }
}
