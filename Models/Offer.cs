using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asp_Corporative.Models
{
    public class Offer : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Başlıq 255 simvoldan uzun ola bilməz.")]
        public required string Title { get; set; }

        [DisplayName("Şəkil")]
        [MaxLength(255)]
        public string? Image { get; set; }

        [MaxLength(255)]
        public string? Video { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }


        [DisplayName("Yaradılma tarixi")]
        public DateTime? CreatedAt { get; set; }
        [DisplayName("Yenilənmə tarixi")]
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }


        [DisplayName("Şəkil")]
        [NotMapped]
        public IFormFile? OfferImage { get; set; }

        [DisplayName("Video")]
        [NotMapped]
        public IFormFile? OfferVideo { get; set; }
    }
}
