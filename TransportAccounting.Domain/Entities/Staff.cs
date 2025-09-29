using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class Staff : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string Position { get; set; } = null!;
        public DateTime HireDate { get; set; }
        public decimal SalaryBase { get; set; }
        public int PhoneNumber { get; set; }
        public ICollection<TripAssignment> TripAssignments { get; set; } = new List<TripAssignment>();
        public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
    }
}
