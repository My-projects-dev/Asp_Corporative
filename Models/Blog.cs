using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asp_Corporative.Models
{
    public class Blog : IBaseEntity, IHasSlug
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Slaq")]
        [Required(ErrorMessage = "Boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Slaq 255 simvoldan uzun ola bilməz.")]
        public required string Slug { get; set; }

        [DisplayName("Şəkil")]
        [MaxLength(255)]
        public string? Image { get; set; }

        [DisplayName("Taq")]
        [Required(ErrorMessage = "Boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Taq 255 simvoldan uzun ola bilməz.")]
        public required string Tags { get; set; }

        [DisplayName("Başlıq")]
        [Required(ErrorMessage = "Boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Başlıq 255 simvoldan uzun ola bilməz.")]
        public required string Title { get; set; }


        [Required(ErrorMessage = "Boş ola bilməz.")]
        [DisplayName("Təsvir")]
        public required string Description { get; set; }

        [DisplayName("Məzmun")]
        [Required(ErrorMessage = "Boş ola bilməz.")]
        public required string Content { get; set; }


        [Required(ErrorMessage = "Boş ola bilməz.")]
        public byte Status { get; set; }


        [DisplayName("Yaradılma tarixi")]
        public DateTime? CreatedAt { get; set; }

        [DisplayName("Yenilənmə tarixi")]
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }


        [DisplayName("Şəkil")]
        [NotMapped]
        public IFormFile? BlogImage { get; set; }
    }
}
