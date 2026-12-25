using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.Enums
{
    public enum LeadStatus
    {
        [Display(Name = "Yeni")] New = 0,
        [Display(Name = "Bilgi / Doğrulama Bekleniyor")] PendingInfo = 2,
        [Display(Name = "Müşteriye Dönüştü")] Converted = 3,
        [Display(Name = "Kayıp")] Lost = 98,
        [Display(Name = "Geçersiz / Mükerrer")] Invalid = 99
    }
}
