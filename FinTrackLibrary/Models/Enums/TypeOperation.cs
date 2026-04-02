
using System.ComponentModel.DataAnnotations;

namespace FinTrackLibrary.Models.Enums
{
    public enum TypeOperation
    {
        [Display(Name = "Доход")]
        Income,

        [Display(Name = "Расход")]
        Expense,

        [Display(Name = "Перевод")]
        Transfer
    }
}
