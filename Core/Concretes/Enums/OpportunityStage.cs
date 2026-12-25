using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.Enums
{
    public enum OpportunityStage
    {
        [Display(Name = "Yeni / İlk Temas")] New = 0,
        [Display(Name = "İhtiyaç Analizi / Uygunluk")] Qualification = 1,
        [Display(Name = "Görüşülüyor")] InDiscussion = 2,
        [Display(Name = "Teklif / Sunum Aşamasında")] Proposal = 3,
        [Display(Name = "Müzakere / Onay Bekliyor")] Negotiation = 4,
        [Display(Name = "Kazanıldı")] ClosedWon = 5,
        [Display(Name = "Kaybedildi")] ClosedLost = 6,
        [Display(Name = "Askıda / Ertelendi")] OnHold = 7
    }
}