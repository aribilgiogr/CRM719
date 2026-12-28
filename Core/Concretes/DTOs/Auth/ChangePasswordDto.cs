using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.DTOs.Auth
{
    public class ChangePasswordDto
    {
        [Display(Name = "Eski Parola"), Required, DataType(DataType.Password)]
        public string OldPassword { get; set; } = null!;

        [Display(Name = "Yeni Parola"), Required, DataType(DataType.Password)]
        public string NewPassword { get; set; } = null!;

        [Display(Name = "Yeni Parola Tekrar"), Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
        public string ConfirmNewPassword { get; set; } = null!;
    }
}
