
using System.ComponentModel.DataAnnotations;

namespace FinTrackLibrary.Models.Enums
{
    public enum TypeAccount
    {
        [Display(Name = "")]
        Наличные,

        [Display(Name = "")]
        Сберегательный_счет,

        [Display(Name = "")]
        Кредитный_счет,

        [Display(Name = "")]
        Вклад,

        [Display(Name = "")]
        Дебетовый_счет,

        [Display(Name = "")]
        Накопительный_счет,

        [Display(Name = "")]
        Финансовая_цель
    }
}
