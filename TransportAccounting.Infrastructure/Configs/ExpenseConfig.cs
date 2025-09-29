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
    public class ExpenseConfig : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Type)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(e => e.Amount);

            builder.HasOne(e => e.Trip)
                   .WithMany(t => t.Expenses)
                   .HasForeignKey(e => e.TripId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}