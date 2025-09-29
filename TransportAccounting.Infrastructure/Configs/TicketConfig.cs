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
    public class TicketConfig : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.PassengerName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.Status)
                   .HasMaxLength(20);

            builder.Property(t => t.PaymentStatus)
                   .HasMaxLength(20);

            builder.HasOne(t => t.Trip)
                   .WithMany(tr => tr.Tickets)
                   .HasForeignKey(t => t.TripId);

            builder.HasOne(t => t.Payment)
                   .WithOne(p => p.Ticket)
                   .HasForeignKey<Payments>(p => p.TicketId);

            builder.HasOne(t => t.Revenue)
                   .WithOne(r => r.Ticket)
                   .HasForeignKey<Revenue>(r => r.TicketId);
        }
    } 
    }
