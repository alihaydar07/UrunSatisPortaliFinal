namespace UrunSatisPortali.Models.Entities
{
    public class CartItem : BaseEntity
    {
        public int AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; } = 1;
    }
}
