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
    public class SalaryConfig : IEntityTypeConfiguration<Salary>
    {
        public void Configure(EntityTypeBuilder<Salary> builder)
        {
            builder.HasKey(s => s.Id); // Id từ BaseEntity

            builder.Property(s => s.Month)
                   .IsRequired()
                   .HasMaxLength(7); // Format YYYY-MM

            builder.Property(s => s.BaseAmount);

            builder.Property(s => s.Bonus);

            builder.Property(s => s.Deduction);

            builder.Property(s => s.NetSalary);

            builder.HasOne(s => s.Staff)
                   .WithMany(st => st.Salaries)
                   .HasForeignKey(s => s.StaffId);
        }
    }
}