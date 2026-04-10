using FinTrackLibrary.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrackLibrary.DTO.Operation
{
    public class OperationDTO
    {
        public int? ServerId { get; set; }

        public int ServerFamilyMemberId { get; set; }

        public int ServerFamilyId { get; set; }

        public DateTime Date { get; set; }

        public TypeOperation Type { get; set; }

        public int? ServerCategoryId { get; set; }

        public decimal Sum { get; set; }

        public int? ServerAccountFromId { get; set; }

        public int? ServerAccountToId { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
