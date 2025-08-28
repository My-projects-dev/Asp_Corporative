using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asp_Corporative.Models
{
    public class Service : IBaseEntity, IHasSlug
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Slaq")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Slaq 255 simvoldan uzun ola bilməz.")]
        public string Slug { get; set; }

        [DisplayName("Şəkil")]
        [MaxLength(255)]
        public string? Image { get; set; }

        [DisplayName("Loqo")]
        [MaxLength(255)]
        public string? Logo { get; set; }

        [DisplayName("Başlıq")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Başlıq 255 simvoldan uzun ola bilməz.")]
        public string Title { get; set; }

        [DisplayName("Təsvir")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(500, ErrorMessage = "Təsvir 500 simvoldan uzun ola bilməz.")]
        public required string Description { get; set; }

        [DisplayName("Məzmun")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public string Content { get; set; }

        [DisplayName("PDF fayl")]
        [MaxLength(300)]
        public string? PdfFile { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }


        [DisplayName("Yaradılma tarixi")]
        public DateTime? CreatedAt { get; set; }
        [DisplayName("Yenilənmə tarixi")]
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }


        [DisplayName("Şəkil")]
        [NotMapped]
        public IFormFile? ServiceImage { get; set; }

        [DisplayName("Loqo")]
        [NotMapped]
        public IFormFile? ServiceLogo { get; set; }

        [DisplayName("PDF fayl")]
        [NotMapped]
        public IFormFile? ServicePdfFile { get; set; }
    }
}
