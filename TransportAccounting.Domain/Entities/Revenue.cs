using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class Revenue : BaseEntity
    {
        public Guid TripId { get; set; }
        public Guid? TicketId { get; set; }
        public decimal Amount { get; set; }
        public string Source { get; set; } = null!;


        // Navigation
        public Trip Trip { get; set; } = null!;
        public Ticket? Ticket { get; set; }
    }

}
