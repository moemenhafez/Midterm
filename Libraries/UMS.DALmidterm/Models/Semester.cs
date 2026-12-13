using System;
using System.Collections.Generic;
using System.Text;

namespace UMS.DALmidterm.Models
{
  public  class Semester :BaseEntity
    {
        public String SemesterName { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
