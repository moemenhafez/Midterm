using System;
using System.Collections.Generic;
using System.Text;

namespace UMS.DALmidterm.Models
{
    public class Students : BaseEntity

    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool IsActive { get; set; }
        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
