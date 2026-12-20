using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.Models.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? UpdatedDate { get; set; }
    }
}
