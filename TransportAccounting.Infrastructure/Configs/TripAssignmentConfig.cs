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
    public class TripAssignmentConfig : IEntityTypeConfiguration<TripAssignment>
    {
        public void Configure(EntityTypeBuilder<TripAssignment> builder)
        {
            builder.HasKey(ta => ta.Id);

            builder.Property(ta => ta.Duty)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasOne(ta => ta.Trip)
                   .WithMany(t => t.TripAssignments)
                   .HasForeignKey(ta => ta.TripId);

            builder.HasOne(ta => ta.Staff)
                   .WithMany(s => s.TripAssignments)
                   .HasForeignKey(ta => ta.StaffId);
        }
    } 
    }
