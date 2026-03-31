using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrackLibrary.DTO.Email
{
    public class EmailConfirmationDTO
    {
        public int UserId { get; set; }

        public string Email { get; set; }
    }
}
