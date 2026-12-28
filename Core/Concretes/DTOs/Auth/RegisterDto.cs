using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.DTOs.Auth
{
    public class RegisterDto
    {
        [Display(Name = "İsim"), Required]
        public string FirstName { get; set; } = null!;

        [Display(Name = "Soyisim"), Required]
        public string LastName { get; set; } = null!;

        [Display(Name = "E-posta Adresi"), Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Display(Name = "Kullanıcı Adı"), Required]
        public string UserName { get; set; } = null!;

        [Display(Name = "Parola"), Required, DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Display(Name = "Parola Tekrar"), Required, DataType(DataType.Password), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = null!;
    }
}
