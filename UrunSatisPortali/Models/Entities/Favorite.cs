namespace UrunSatisPortali.Models.Entities
{
    // Kullanıcının favori listesi
    public class Favorite : BaseEntity
    {
        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
