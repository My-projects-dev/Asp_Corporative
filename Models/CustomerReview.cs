using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asp_Corporative.Models
{
    public class CustomerReview : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Şəkil")]
        [MaxLength(250)]
        public string? Image { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(250, ErrorMessage = "Peşə adı 250 simvoldan uzun ola bilməz.")]
        public string Profession { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(50, ErrorMessage = "Tam ad 50 simvoldan uzun ola bilməz.")]
        public string Fullname { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }


        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        
        [DisplayName("Şəkil")]
        [NotMapped]
        public IFormFile? CustomerImage { get; set; }
    }
}
