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
    public class RevenueConfig : IEntityTypeConfiguration<Revenue>
    {
        public void Configure(EntityTypeBuilder<Revenue> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Amount);

            builder.Property(r => r.Source)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasOne(r => r.Trip)
                   .WithMany(t => t.Revenues)
                   .HasForeignKey(r => r.TripId);

            builder.HasOne(r => r.Ticket)
                   .WithOne(t => t.Revenue)
                   .HasForeignKey<Revenue>(r => r.TicketId);
        }
    }
}
