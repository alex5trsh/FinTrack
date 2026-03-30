
using System.ComponentModel.DataAnnotations;

namespace FinTrackLibrary.Models.Enums
{
    public enum Status
    {
        [Display(Name = "Достигнуто")]
        Achieved,

        [Display(Name = "В процессе")]
        InProcess,

        [Display(Name = "Приостановлено")]
        Paused,

        [Display(Name = "Отменено")]
        Canceled
    }
}
