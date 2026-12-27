using Accounting.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Infrastructure.Configurations
{
    public class PayStubConfiguration : IEntityTypeConfiguration<PayStub>
    {
        public void Configure(EntityTypeBuilder<PayStub> builder)
        {
            builder.ToTable("PayStubs", x =>
            {
                x.HasCheckConstraint("CK_PayStubs_BaseSalary", "\"BaseSalary\" > 0");
                x.HasCheckConstraint("CK_PayStubs_IncomeTax", "\"IncomeTax\" > 0");
            });
            builder.HasKey(x => x.Id)
                   .HasName("PK_PayStubs");
            builder.Property(x => x.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property(x => x.BaseSalary)
                   .HasColumnName("BaseSalary")
                   .IsRequired()
                   .HasPrecision(18, 2);
            builder.Property(x => x.Bonus)
                   .HasColumnName("Bonus")
                   .HasDefaultValue(0m)
                   .HasPrecision(18, 2);
            builder.Property(x => x.OtherAccruals)
                   .HasColumnName("OtherAccruals")
                   .HasDefaultValue(0m)
                   .HasPrecision(18, 2);
            builder.Property(x => x.IncomeTax)
                   .HasColumnName("IncomeTax")
                   .IsRequired()
                   .HasPrecision(18, 2);
            builder.Property(x => x.PensionContribution)
                   .HasColumnName("PensionContribution")
                   .HasDefaultValue(0m)
                   .HasPrecision(18, 2);
            builder.Property(x => x.OtherDeductions)
                   .HasColumnName("OtherDeductions")
                   .HasDefaultValue(0m)
                   .HasPrecision(18, 2);
            builder.Ignore(x => x.TotalAccrued);
            builder.Ignore(x => x.TotalDeducted);
            builder.Ignore(x => x.NetAmount);
            builder.HasOne(x => x.User)
                   .WithMany(x => x.PayStubs)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Account)
                   .WithMany(x => x.PayStubs)
                   .HasForeignKey(x => x.AccountId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Category)
                   .WithMany(x => x.PayStubs)
                   .HasForeignKey(x => x.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Transaction)
                   .WithMany(x => x.PayStubs)
                   .HasForeignKey(x => x.TransactionId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.PlaseOfWork)
                   .WithMany(x => x.PayStubs)
                   .HasForeignKey(x => x.PlaseOfWorkId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.WorkDays)
                   .WithOne(x => x.PayStubs)
                   .HasForeignKey(x => x.PayStubId)
                   .OnDelete(DeleteBehavior.Restrict);
        
        }
    }
}
