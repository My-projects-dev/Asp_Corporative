using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Asp_Corporative.Models
{
    public class Category : IBaseEntity
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Kateqoriya adı")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(100, ErrorMessage = "Ad 100 simvoldan uzun ola bilməz.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }

        public ICollection<Portfolio> Portfolios { get; set; } = new List<Portfolio>();


        [DisplayName("Yaradılma tarixi")]
        public DateTime? CreatedAt { get; set; }
        [DisplayName("Yenilənmə tarixi")]
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
