using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asp_Corporative.Models
{
    public class Team : IBaseEntity, IHasSlug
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

        [DisplayName("PDF fayl")]
        [MaxLength(300)]
        public string? PdfFile { get; set; }

        [DisplayName("Ad")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(50, ErrorMessage = "Ad 50 simvoldan uzun ola bilməz.")]
        public required string Name { get; set; }

        [DisplayName("Soyad")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(50, ErrorMessage = "Soyad 50 simvoldan uzun ola bilməz.")]
        public string Surname { get; set; }

        [DisplayName("Peşə")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(100, ErrorMessage = "Peşə 100 simvoldan uzun ola bilməz.")]
        public string Profession { get; set; }

        [DisplayName("Feysbuk")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(300, ErrorMessage = "Feysbuk 300 simvoldan uzun ola bilməz.")]
        [RegularExpression(@"^(https?:\/\/)?(www\.)?facebook\.com\/[A-Za-z0-9\.]+\/?$",
            ErrorMessage = "Zəhmət olmasa düzgün Facebook hesabı daxil edin.")]
        public string Facebook { get; set; }

        [DisplayName("X")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(300, ErrorMessage = "Tviter 300 simvoldan uzun ola bilməz.")]
        [RegularExpression(@"^(https?:\/\/)?(www\.)?x\.com\/[A-Za-z0-9_]+\/?$",
            ErrorMessage = "Zəhmət olmasa düzgün X hesabı daxil edin.")]
        public string Twitter { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(300, ErrorMessage = "Linkedin 300 simvoldan uzun ola bilməz.")]
        [RegularExpression(@"^(https?:\/\/)?([a-z]{2,3}\.)?linkedin\.com\/(in|company)\/[A-Za-z0-9\-_]+\/?$",
            ErrorMessage = "Zəhmət olmasa düzgün LinkedIn hesabı daxil edin.")]

        public string Linkedin { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [EmailAddress(ErrorMessage = "Düzgün e-poçt daxil edin.")]
        [StringLength(100, ErrorMessage = "E-poçt 100 simvoldan uzun ola bilməz.")]
        public string Email { get; set; }

        [DisplayName("Telefon")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [Phone(ErrorMessage = "Telefon nömrəsi düzgün deyil.")]
        [StringLength(20, ErrorMessage = "Telefon 20 simvoldan uzun ola bilməz.")]

        public string Phone { get; set; }

        [DisplayName("Poçt")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        [StringLength(100, ErrorMessage = "100 simvoldan uzun ola bilməz.")]
        public string PoBox { get; set; }

        [DisplayName("Təsvir")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public required string Description { get; set; }

        [DisplayName("Hakkında")]
        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public string About { get; set; }

        [Required(ErrorMessage = "Bu xana boş ola bilməz.")]
        public byte Status { get; set; }


        [DisplayName("Yaradılma tarixi")]
        public DateTime? CreatedAt { get; set; }
        [DisplayName("Yenilənmə tarixi")]
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }


        [DisplayName("Şəkil")]
        [NotMapped]
        public IFormFile? TeamImage { get; set; }


        [DisplayName("PDF fayl")]
        [NotMapped]
        public IFormFile? TeamPdfFile { get; set; }
    }
}
