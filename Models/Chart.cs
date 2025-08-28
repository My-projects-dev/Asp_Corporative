using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Asp_Corporative.Models
{
    public class Chart : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Başlıq")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [MaxLength(255)]
        [StringLength(255, ErrorMessage = "Başlıq 255 simvoldan uzun ola bilməz.")]
        public string Title { get; set; }



        [DisplayName("Məzmun")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public string Content { get; set; }



        [DisplayName("Məkan")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public int Location { get; set; }


        [DisplayName("Məsləhətçi")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public int Consultant { get; set; }


        [DisplayName("Proyekt sayı")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public int Project { get; set; }

        
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }



        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
