using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asp_Corporative.Models
{
    public class Setting : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Açar")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Açar söz 255 simvoldan uzun ola bilməz.")]
        public required string Key { get; set; }

        [DisplayName("Dəyər")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(255, ErrorMessage = "Dəyər 255 simvoldan uzun ola bilməz.")]
        public string Value { get; set; }

        [DisplayName("Şəkil")]
        [MaxLength(255)]
        public string? Image { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }


        [DisplayName("Yaradılma tarixi")]
        public DateTime? CreatedAt { get; set; }
        [DisplayName("Yenilənmə tarixi")]
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }


        [DisplayName("Şəkil")]
        [NotMapped]
        public IFormFile? SettingImage { get; set; }
    }
}
