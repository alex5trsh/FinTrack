
using System.ComponentModel.DataAnnotations;

namespace FinTrackLibrary.Models.Enums
{
    public enum TypeCategory
    {
        [Display(Name = "Доход")]
        Income,

        [Display(Name = "Расход")]
        Expense
    }
}
