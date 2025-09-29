using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class Bus : BaseEntity
    {
        public string LicensePlate { get; set; } = null!;
        public string? Model { get; set; }
        public int SeatCount { get; set; }
        public decimal? FuelNorm { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string Status { get; set; } = null!;
        public ICollection<Trip> Trips { get; set; } = new List<Trip>();

    }
}
