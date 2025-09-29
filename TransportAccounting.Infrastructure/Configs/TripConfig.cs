using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities;

namespace TransportAccounting.Infrastructure.Configs
{
    public class TripConfig : IEntityTypeConfiguration<Trip>
    {
        public void Configure(EntityTypeBuilder<Trip> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.TicketPrice);

            builder.Property(t => t.Status)
                   .HasMaxLength(20);

            builder.HasOne(t => t.Route)
                   .WithMany(r => r.Trips)
                   .HasForeignKey(t => t.RouteId);

            builder.HasOne(t => t.Bus)
                   .WithMany(b => b.Trips)
                   .HasForeignKey(t => t.BusId);
        }
    }

}
