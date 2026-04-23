
using System.ComponentModel.DataAnnotations;

namespace FinTrackLibrary.Models.Enums
{
    public enum TypeReminder
    {
        [Display(Name = "Превышение лимита")]
        ExceedingLimit,

        [Display(Name = "Предстоящий платеж")]
        UpcomingPayment,

        [Display(Name = "Плановое списание")]
        ScheduledWithdrawal,

        [Display(Name = "Накопление")]
        Accumulation,

        [Display(Name = "Цель_достигнута")]
        GoalAchieved
    }
}
