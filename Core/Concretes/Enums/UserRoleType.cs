using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.Enums
{
    public enum UserRoleType
    {
        [Display(Name = "Yönetici")] 
        Admin,
        [Display(Name = "Satış Sorumlusu")]
        SalesPerson
    }
}
