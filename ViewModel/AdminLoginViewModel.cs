using System.ComponentModel.DataAnnotations;

namespace Asp_Corporative.ViewModel
{
    public class AdminLoginViewModel
    {
        [Required(ErrorMessage = "Username tələb olunur.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifrə tələb olunur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
