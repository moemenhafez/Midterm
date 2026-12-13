using System;
using System.Collections.Generic;
using System.Text;

namespace UMS.DALmidterm.Models
{
    public class Registration : BaseEntity
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int semesterId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public Students Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public Semester Semester { get; set; } = null!;
    }
}
