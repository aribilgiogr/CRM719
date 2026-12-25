using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.Enums
{
    public enum LeadSource
    {
        [Display(Name = "Bilinmiyor")] Unknown = 0,
        [Display(Name = "Gelen Çağrı")] Inbound = 1,
        [Display(Name = "Giden Kampanya")] Outbound = 2,
        [Display(Name = "Web / Dijital")] Web = 3,
        [Display(Name = "Sosyal Medya")] Social = 4,
        [Display(Name = "SMS / E-posta")] Campaign = 5,
        [Display(Name = "Referans")] Referral = 6,
        [Display(Name = "Fuar")] TradeShow = 7,
        [Display(Name = "Diğer")] Other = 99
    }
}