using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.DTOs.Auth
{
    public class ResetPasswordDto
    {
        [Required]
        public string AutheticationToken { get; set; } = null!;

        [Display(Name = "Yeni Parola"), Required, DataType(DataType.Password)]
        public string NewPassword { get; set; } = null!;

        [Display(Name = "Yeni Parola Tekrar"), Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
        public string ConfirmNewPassword { get; set; } = null!;
    }
}
