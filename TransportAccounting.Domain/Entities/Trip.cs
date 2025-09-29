using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class Trip : BaseEntity
    {
        public Guid RouteId { get; set; }
        public Guid BusId { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public decimal TicketPrice { get; set; }
        public string Status { get; set; } = "Scheduled";


        // Navigation
        public Route Route { get; set; } = null!;
        public Bus Bus { get; set; } = null!;
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<TripAssignment> TripAssignments { get; set; } = new List<TripAssignment>();
        public ICollection<Revenue> Revenues { get; set; } = new List<Revenue>();
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public ICollection<AccountingEntry> AccountingEntries { get; set; } = new List<AccountingEntry>();
    }
}
