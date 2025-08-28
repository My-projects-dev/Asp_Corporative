using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Asp_Corporative.Models
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Boş ola bilməz.")]
        [MaxLength(100)]
        [DisplayName("Email")]
        [EmailAddress(ErrorMessage = "Düzgün e-poçt daxil edin.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Boş ola bilməz.")]
        [MaxLength(255)]
        [DisplayName("Şifrə")]
        public string Password { get; set; }


    }
}
