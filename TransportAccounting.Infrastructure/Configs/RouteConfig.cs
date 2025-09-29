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
    public class RouteConfig : IEntityTypeConfiguration<Route>
    {
        public void Configure(EntityTypeBuilder<Route> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.StartPoint)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(r => r.EndPoint)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(r => r.DistanceKm);

            builder.Property(r => r.DefaultTicketPrice);
        }
    }
}
