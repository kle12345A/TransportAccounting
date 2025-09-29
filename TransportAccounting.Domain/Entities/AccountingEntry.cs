using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class AccountingEntry : BaseEntity
    {
        public DateTime Date { get; set; }
        public string Type { get; set; } = null!; // Debit / Credit
        public string AccountCode { get; set; } = null!;
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public Guid? TripId { get; set; }

        // Navigation
        public Trip? Trip { get; set; }
    }
}
