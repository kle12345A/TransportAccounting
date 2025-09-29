using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TransportAccounting.Domain.Entities;

namespace TransportAccounting.Infrastructure.Context
{
    public class TransportDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public TransportDbContext(DbContextOptions<TransportDbContext> options) : base(options) { }

        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Bus> Buses { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<TripAssignment> TripAssignments { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Revenue> Revenues { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<AccountingEntry> AccountingEntries { get; set; }
        public DbSet<Payments> Payments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
