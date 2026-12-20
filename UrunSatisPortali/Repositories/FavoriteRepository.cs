using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Repositories
{
    public class FavoriteRepository : GenericRepository<Favorite>
    {
        public FavoriteRepository(AppDbContext context) : base(context)
        {
        }

        public List<Favorite> GetByUser(int userId)
        {
            return _dbSet.Include(f => f.Product).ThenInclude(p => p!.Category)
                         .Include(f => f.Product).ThenInclude(p => p!.Reviews.Where(r => r.IsApproved))
                         .Where(f => f.AppUserId == userId && f.Product != null && f.Product.IsActive)
                         .OrderByDescending(f => f.CreatedDate)
                         .ToList();
        }

        public List<int> GetProductIds(int userId)
        {
            return _dbSet.Where(f => f.AppUserId == userId).Select(f => f.ProductId).ToList();
        }

        public Favorite? Get(int userId, int productId)
        {
            return _dbSet.FirstOrDefault(f => f.AppUserId == userId && f.ProductId == productId);
        }
    }
}
