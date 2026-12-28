using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.DTOs.Auth
{
    public class ForgotPasswordDto
    {
        [Display(Name = "E-posta Adresi"), Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Display(Name = "E-posta Adresi Tekrar"), Required, EmailAddress, Compare(nameof(Email))]
        public string ConfirmEmail { get; set; } = null!;
    }
}
