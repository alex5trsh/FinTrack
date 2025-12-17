using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.DTO
{
    public class PieChartPointDTO
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
