using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.DTO
{
    public class ProgressBarChartPointDTO
    {
        public string Label { get; set; }

        public decimal Max { get; set; }

        public decimal Current { get; set; }
    }
}
