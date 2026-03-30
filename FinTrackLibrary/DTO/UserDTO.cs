using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrackLibrary.DTO
{
    public class UserDTO
    {

        public int? ServerId { get; set; }

        public string Name { get; set; }

        public string Surname { get; set; }

        public string? Password { get; set; }

        //public string Email { get; set; }

        //public string? AccessToken { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
