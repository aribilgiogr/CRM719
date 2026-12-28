using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.DTOs.Auth
{
    public class LoginDto
    {
        [Display(Name = "Kullanıcı Adı"), Required]
        public string UserName { get; set; } = null!;

        [Display(Name = "Parola"), Required, DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }
    }
}
