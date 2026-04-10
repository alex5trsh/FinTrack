using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrackLibrary.DTO.Budget
{
    public class BudgetDTO
    {
        public int? ServerId { get; set; }

        public int ServerFamilyMemberId { get; set; }

        public int ServerFamilyId { get; set; }

        public int? ServerCategoryId { get; set; }

        public int? ServerAccountId { get; set; }

        public DateTime StartOfPeriod { get; set; }

        public DateTime EndOfPeriod { get; set; }

        public decimal LimitAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
