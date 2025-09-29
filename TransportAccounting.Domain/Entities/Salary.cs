using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class Salary: BaseEntity
    {
        
        public Guid StaffId { get; set; }
        public string Month { get; set; } = null!; // YYYY-MM
        public decimal BaseAmount { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deduction { get; set; }
        public decimal NetSalary { get; set; }
        

        // Navigation
        public Staff Staff { get; set; } = null!;
    }
}
