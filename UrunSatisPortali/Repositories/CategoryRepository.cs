using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Repositories
{
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public List<Category> GetActiveList()
        {
            return _dbSet.Where(c => c.IsActive).OrderBy(c => c.Name).ToList();
        }

        // Admin listesi: her kategorinin ürün sayısı ile birlikte
        public List<Category> GetListWithProducts()
        {
            return _dbSet.Include(c => c.Products).OrderBy(c => c.Name).ToList();
        }

        public bool HasProducts(int id)
        {
            return _context.Products.Any(p => p.CategoryId == id);
        }

        public bool NameExists(string name, int excludeId = 0)
        {
            return _dbSet.Any(c => c.Name == name && c.Id != excludeId);
        }
    }
}
