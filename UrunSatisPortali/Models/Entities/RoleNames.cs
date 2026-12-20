namespace UrunSatisPortali.Models.Entities
{
    // Sistemde sabit olan roller. Bu roller panelden silinemez.
    public static class RoleNames
    {
        public const string Admin = "Admin";         // Her şeye yetkili
        public const string Personel = "Personel";   // Ürün, kategori, sipariş, yorum, mesaj yönetimi
        public const string Uye = "Uye";             // Site üyesi (müşteri)

        // [Authorize(Roles = RoleNames.Yonetim)] -> Admin veya Personel girebilir
        public const string Yonetim = Admin + "," + Personel;

        public static readonly string[] SystemRoles = { Admin, Personel, Uye };
    }
}
