using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asp_Corporative.Models
{
    public class Slider : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Başlıq")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Başlıq 255 simvoldan uzun ola bilməz.")]
        public required string Title { get; set; }

        [DisplayName("Alt başlıq")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Alt başlıq 255 simvoldan uzun ola bilməz.")]
        public required string Subtitle { get; set; }

        [DisplayName("Şəkil")]
        [MaxLength(255)]
        public string? Image { get; set; }

        [DisplayName("Düymə adı")]
        [StringLength(255, ErrorMessage = "Düymə adı 255 simvoldan uzun ola bilməz.")]
        public string? ButtonTitle { get; set; }

        [DisplayName("URL")]
        [StringLength(255, ErrorMessage = "URL 255 simvoldan uzun ola bilməz.")]
        public string? ButtonUrl { get; set; }


        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }


        [DisplayName("Yaradılma tarixi")]
        public DateTime? CreatedAt { get; set; }
        [DisplayName("Yenilənmə tarixi")]
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }


        [DisplayName("Şəkil")]
        [NotMapped]
        public IFormFile? SliderImage { get; set; }
    }
}
