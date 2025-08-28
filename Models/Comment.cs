using System.ComponentModel.DataAnnotations;

namespace Asp_Corporative.Models
{
    public class Comment : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(20)]
        [StringLength(20, ErrorMessage = "Ad 20 simvoldan uzun ola bilməz.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [EmailAddress(ErrorMessage = "Düzgün e-poçt daxil edin.")]
        [StringLength(100, ErrorMessage = "E-poçt 100 simvoldan uzun ola bilməz.")]
        public string Email { get; set; }


        [Phone(ErrorMessage = "Telefon nömrəsi düzgün deyil.")]
        [StringLength(20, ErrorMessage = "Telefon 20 simvoldan uzun ola bilməz.")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public string CommentText { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
