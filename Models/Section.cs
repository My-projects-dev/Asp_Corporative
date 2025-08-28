using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Asp_Corporative.Models
{
    public class Section : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Başlıq")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Başlıq 255 simvoldan uzun ola bilməz.")]
        public string Title { get; set; }

        [DisplayName("Təsvir")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "URL 255 simvoldan uzun ola bilməz.")]
        [RegularExpression(@"^(https?://)?([\da-z\.-]+)\.([a-z\.]{2,6})([/\w \.-]*)*/?$",
            ErrorMessage = "Zəhmət olmasa düzgün URL daxil edin.")]
        public string Link { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }



        [DisplayName("Yaradılma tarixi")]
        public DateTime? CreatedAt { get; set; }
        [DisplayName("Yenilənmə tarixi")]
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
