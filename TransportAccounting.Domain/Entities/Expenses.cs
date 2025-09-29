using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class Expense : BaseEntity
    {
        public Guid? TripId { get; set; }
        public string Type { get; set; } = null!;
        public decimal Amount { get; set; }
        public string? Description { get; set; }


        // Navigation
        public Trip? Trip { get; set; }
    }
}
