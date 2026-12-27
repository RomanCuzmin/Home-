using Accounting.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Infrastructure.Configurations
{
    public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
    {
        public void Configure(EntityTypeBuilder<Budget> builder)
        {
            builder.ToTable("Budgets", x =>
            {
                x.HasCheckConstraint("CK_Budgets_PlannedAmount", "\"PlannedAmount\" >= 0");
            });
            builder.HasKey(x => x.Id)
                   .HasName("PK_Budgets");
            builder.Property(x => x.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property(x => x.PlannedAmount)
                   .HasColumnName("PlannedAmount")
                   .IsRequired()
                   .HasPrecision(18, 2);
            builder.Property(x => x.StartDate)
                   .HasColumnName("StartDate")
                   .IsRequired();
            builder.Property(x => x.EndDate)
                   .HasColumnName("EndDate")
                   .IsRequired();
            builder.Property(x => x.StartDate)
                   .HasColumnName("StartDate")
                   .IsRequired();
            builder.HasOne(x => x.User)
                   .WithMany(x => x.Budgets)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.User)
                   .WithMany(x => x.Budgets)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}