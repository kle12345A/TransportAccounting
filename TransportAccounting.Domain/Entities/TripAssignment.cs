using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class TripAssignment : BaseEntity
    {
        public Guid TripId { get; set; }
        public Guid StaffId { get; set; }
        public string Duty { get; set; } = null!; // Driver, Assistant

        // Navigation
        public Trip Trip { get; set; } = null!;
        public Staff Staff { get; set; } = null!;
    }
}
