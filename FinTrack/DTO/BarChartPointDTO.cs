using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.DTO
{
    public class BarChartPointDTO
    {
        public string Label { get; set; }

        public decimal Income { get; set; }

        public decimal Expense { get; set; }

        public decimal IncomingTransfer { get; set; }

        public decimal OutgoingTransfer { get; set; }

    }
}
