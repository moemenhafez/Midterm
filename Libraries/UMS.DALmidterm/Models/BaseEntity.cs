using System;
using System.Collections.Generic;
using System.Text;

namespace UMS.DALmidterm.Models
{
    public class BaseEntity
    {
        [key]
        public int Id { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModificationDate { get; set; }
        public int TenantId { get; set; }
    }
}
