using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class Payments : BaseEntity
    {
        public Guid TicketId { get; set; }
        public string Method { get; set; } = null!; // Cash, Card, Bank
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Ticket Ticket { get; set; } = null!;
    }
}
