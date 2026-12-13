using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace UMS.DALmidterm.Models
{
    public class Course : BaseEntity

    {
        [Required]
       public string CourseName { get; set; } =null!;
        [Required]
        public string CourseCode { get; set; } = null!;
        public int Credits { get; set; }
        public List<Registration> Registrations { get; set; } = new List<Registration>();

    }
}
