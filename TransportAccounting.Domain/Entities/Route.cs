using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class Route : BaseEntity
    {
        public string StartPoint { get; set; } = null!;
        public string EndPoint { get; set; } = null!;
        public decimal DistanceKm { get; set; }
        public decimal DefaultTicketPrice { get; set; }

        // Navigation
        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
}
