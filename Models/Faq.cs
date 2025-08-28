using System.ComponentModel.DataAnnotations;

namespace Asp_Corporative.Models
{
    public class Faq : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Answer { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(555, ErrorMessage = "Sual 555 simvoldan uzun ola bilməz.")]
        public string Question { get; set; }

        [Required]
        public byte Status { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
