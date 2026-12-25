using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.Enums
{
    public enum ActionType
    {
        [Display(Name = "Arama")] Call = 1,
        [Display(Name = "Ön Görüşme / Uygunluk")] Qualification = 2,
        [Display(Name = "Toplantı")] Meeting = 3,
        [Display(Name = "Demo / Sunum")] Demo = 4,
        [Display(Name = "Görev")] Task = 5,
        [Display(Name = "Takip")] FollowUp = 6,
        [Display(Name = "Geri Arama")] Callback = 7,
        [Display(Name = "WhatsApp")] WhatsApp = 8,
        [Display(Name = "SMS")] Sms = 9,
        [Display(Name = "E-posta")] Email = 10,
        [Display(Name = "Doğrulama")] Verification = 11,
        [Display(Name = "Not")] Note = 12,
        [Display(Name = "Yönlendirme / Aktarım")] Transfer = 13
    }
}
