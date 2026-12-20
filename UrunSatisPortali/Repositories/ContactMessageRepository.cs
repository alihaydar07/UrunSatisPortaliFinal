using UrunSatisPortali.Data;
using UrunSatisPortali.Models.Entities;

namespace UrunSatisPortali.Repositories
{
    public class ContactMessageRepository : GenericRepository<ContactMessage>
    {
        public ContactMessageRepository(AppDbContext context) : base(context)
        {
        }

        public List<ContactMessage> GetListOrdered()
        {
            return _dbSet.OrderBy(m => m.IsRead).ThenByDescending(m => m.CreatedDate).ToList();
        }
    }
}
