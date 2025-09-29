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
    public class PaymentConfig : IEntityTypeConfiguration<Payments>
    {
        public void Configure(EntityTypeBuilder<Payments> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Method)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(p => p.Amount);

            builder.HasOne(p => p.Ticket)
                   .WithOne(t => t.Payment)
                   .HasForeignKey<Payments>(p => p.TicketId);
        }
    }
}