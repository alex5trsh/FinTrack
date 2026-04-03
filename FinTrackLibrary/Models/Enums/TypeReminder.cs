
using System.ComponentModel.DataAnnotations;

namespace FinTrackLibrary.Models.Enums
{
    public enum TypeReminder
    {
        [Display(Name = "")]
        Превышение_лимита,

        [Display(Name = "")]
        Предстоящий_платеж,

        [Display(Name = "")]
        Плановое_списание,

        [Display(Name = "")]
        Накопление,

        [Display(Name = "")]
        Цель_достигнута
    }
}
