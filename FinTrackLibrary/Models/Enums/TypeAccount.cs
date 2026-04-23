
using System.ComponentModel.DataAnnotations;

namespace FinTrackLibrary.Models.Enums
{
    public enum TypeAccount
    {
        [Display(Name = "Наличные")]
        Cash,

        [Display(Name = "Сберегательный_счет")]
        SavingsAccount,

        [Display(Name = "Кредитный_счет")]
        CreditAccount,

        [Display(Name = "Вклад")]
        Deposit,

        [Display(Name = "Дебетовый_счет")]
        DebitAccount,

        [Display(Name = "Накопительныйсчет")]
        AccumulateAccount,

        [Display(Name = "Финансовая цель")]
        FinancialGoal
    }
}
