using FinTrackLibrary.Models;
using FinTrackLibrary.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrackLibrary.DTO.Category
{
    public class CategoryDTO
    {
        public int? ServerId { get; set; }

        public int ServerFamilyMemberId { get; set; }

        public int ServerFamilyId { get; set; }

        public int? ServerParentCategoryId { get; set; }

        public string Name { get; set; }

        public TypeCategory Type { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

    }
}
