using Accounting.Domain.Entites;
using Accounting.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Infrastructure.Configurations
{
    public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.ToTable("Receipts", x =>
            {
                x.HasCheckConstraint("CK_Receipts_NotEmpty", "LENGTH(\"StoreName\") > 0");
                x.HasCheckConstraint("CK_Receipts_TotalAmount", "\"TotalAmount\" > 0");
            });
            builder.HasKey(x => x.Id)
                   .HasName("PK_Receipt");
            builder.Property(x => x.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property("Date")
                   .HasColumnName("Date")
                   .IsRequired();
            builder.Property(x => x.StoreName)
                   .HasColumnName("StoreName")
                   .IsRequired()
                   .HasMaxLength(50);
            builder.Property(x => x.TotalAmount)
                   .HasColumnName("TotalAmount")
                   .IsRequired()
                   .HasPrecision(18, 2);
            builder.Property(x => x.PaymentMethod)
                   .HasColumnName("PaymentMethod")
                   .IsRequired()
                   .HasConversion<int>();
            builder.Property(x => x.Notes)
                   .HasColumnName("Notes")
                   .HasMaxLength(200);
            builder.HasOne(x => x.User)
                   .WithMany(x => x.Receipts)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Category)
                   .WithMany(x => x.Receipts)
                   .HasForeignKey(x => x.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.Items)
                   .WithOne(x => x.Receipt)
                   .HasForeignKey(x => x.ReceiptId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
