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
    public class AccountingEntryConfig : IEntityTypeConfiguration<AccountingEntry>
    {
        public void Configure(EntityTypeBuilder<AccountingEntry> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Type)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(a => a.AccountCode)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(a => a.Amount);

            builder.HasOne(a => a.Trip)
                   .WithMany(t => t.AccountingEntries)
                   .HasForeignKey(a => a.TripId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}