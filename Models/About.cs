using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asp_Corporative.Models
{
    public class About : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(255)]
        public string? Icon { get; set; }

        [DisplayName("İkon başlığı")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(50, ErrorMessage = "İkon başlığı 50 simvoldan uzun ola bilməz.")]
        public required string IconTitle { get; set; }


        [DisplayName("Başlıq")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Başlıq 255 simvoldan uzun ola bilməz.")]
        public required string Title { get; set; }


        [DisplayName("Təsvir")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public required string Description { get; set; }


        [DisplayName("Məzmun")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public string Content { get; set; }


        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }


        [DisplayName("Yaradılma tarixi")]
        public DateTime? CreatedAt { get; set; }
        [DisplayName("Yaradılma tarixi")]
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }


        [DisplayName("Ikon")]
        [NotMapped]
        public IFormFile? AboutIcon { get; set; }
    }
}
