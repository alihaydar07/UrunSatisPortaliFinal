using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Repositories
{
    public class CartRepository : GenericRepository<CartItem>
    {
        public CartRepository(AppDbContext context) : base(context)
        {
        }

        public List<CartItem> GetByUser(int userId)
        {
            return _dbSet.Include(c => c.Product)
                         .Where(c => c.AppUserId == userId)
                         .OrderBy(c => c.Id)
                         .ToList();
        }

        public CartItem? GetItem(int userId, int productId)
        {
            return _dbSet.FirstOrDefault(c => c.AppUserId == userId && c.ProductId == productId);
        }

        public int GetCount(int userId)
        {
            return _dbSet.Where(c => c.AppUserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
        }
    }
}
