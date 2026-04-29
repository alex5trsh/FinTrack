
using System.ComponentModel.DataAnnotations;

namespace FinTrackLibrary.Models.Enums
{
    public enum TypeAccount
    {
        [Display(Name = "Наличные")]
        Cash,

        [Display(Name = "Сберегательный счет")]
        SavingsAccount,

        [Display(Name = "Кредитный счет")]
        CreditAccount,

        [Display(Name = "Вклад")]
        Deposit,

        [Display(Name = "Дебетовый счет")]
        DebitAccount,

        [Display(Name = "Накопительный счет")]
        AccumulateAccount,

        [Display(Name = "Финансовая цель")]
        FinancialGoal
    }
}
