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
    public class BusConfig : IEntityTypeConfiguration<Bus>
    {
        public void Configure(EntityTypeBuilder<Bus> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.LicensePlate)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(b => b.Model)
                   .HasMaxLength(100);

            builder.Property(b => b.SeatCount)
                   .IsRequired();

            builder.Property(b => b.Status)
                   .HasMaxLength(20);
        }
    }
}
