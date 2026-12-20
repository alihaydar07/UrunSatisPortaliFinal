using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Repositories
{
    public class ProductRepository : GenericRepository<Product>
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public List<Product> GetListWithCategory()
        {
            return _dbSet.Include(p => p.Category)
                         .OrderByDescending(p => p.Id)
                         .ToList();
        }

        public Product? GetByIdWithCategory(int id)
        {
            return _dbSet.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
        }

        // Vitrin: sadece aktif ürünler ve aktif kategoriler (+ onaylı yorumlar, puan ortalaması için)
        private IQueryable<Product> ActiveQuery()
        {
            return _dbSet.Include(p => p.Category)
                         .Include(p => p.Reviews.Where(r => r.IsApproved))
                         .Where(p => p.IsActive && p.Category != null && p.Category.IsActive);
        }

        public List<Product> GetFeatured(int count)
        {
            return ActiveQuery().Where(p => p.IsFeatured)
                                .OrderByDescending(p => p.Id)
                                .Take(count).ToList();
        }

        public List<Product> GetLatest(int count)
        {
            return ActiveQuery().OrderByDescending(p => p.CreatedDate)
                                .ThenByDescending(p => p.Id)
                                .Take(count).ToList();
        }

        public Product? GetActiveById(int id)
        {
            return ActiveQuery().FirstOrDefault(p => p.Id == id);
        }

        // Ürün detay sayfası: onaylı yorumlar ve yorum yapan kullanıcılar ile
        public Product? GetDetail(int id)
        {
            return _dbSet.Include(p => p.Category)
                         .Include(p => p.Reviews.Where(r => r.IsApproved).OrderByDescending(r => r.CreatedDate))
                             .ThenInclude(r => r.AppUser)
                         .FirstOrDefault(p => p.Id == id && p.IsActive && p.Category != null && p.Category.IsActive);
        }

        public List<Product> GetRelated(int categoryId, int excludeId, int count)
        {
            return ActiveQuery().Where(p => p.CategoryId == categoryId && p.Id != excludeId)
                                .Take(count).ToList();
        }

        // Mağaza sayfası: kategori + arama + fiyat aralığı + sıralama + sayfalama
        public List<Product> Search(int? categoryId, string? search, decimal? minPrice, decimal? maxPrice,
                                    string? sort, int page, int pageSize, out int totalCount)
        {
            var query = ActiveQuery();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search) || p.Category!.Name.Contains(search));

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name" => query.OrderBy(p => p.Name),
                "popular" => query.OrderByDescending(p => p.OrderItems.Sum(oi => (int?)oi.Quantity) ?? 0),
                _ => query.OrderByDescending(p => p.Id)
            };

            totalCount = query.Count();
            return query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }

        // En çok satan ürünler (iptal edilen siparişler hariç)
        public List<Product> GetBestSellers(int count)
        {
            return ActiveQuery()
                .OrderByDescending(p => p.OrderItems
                    .Where(oi => oi.Order!.Status != OrderStatus.IptalEdildi)
                    .Sum(oi => (int?)oi.Quantity) ?? 0)
                .Take(count).ToList();
        }

        public List<Product> GetLowStock(int limit, int count)
        {
            return _dbSet.Where(p => p.Stock <= limit)
                         .OrderBy(p => p.Stock)
                         .Take(count).ToList();
        }

        public bool HasOrders(int id)
        {
            return _context.OrderItems.Any(oi => oi.ProductId == id);
        }
    }
}
