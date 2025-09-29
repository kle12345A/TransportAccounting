using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class Ticket : BaseEntity
    {
      public Guid TripId { get; set; }
        public string PassengerName { get; set; } = null!;
        public int SeatNo { get; set; }
        public string Status { get; set; } = "Booked";
        public string PaymentStatus { get; set; } = "Unpaid";

        // Navigation
        public Trip Trip { get; set; } = null!;
        public Payments? Payment { get; set; }
        public Revenue? Revenue { get; set; }
    }

}
