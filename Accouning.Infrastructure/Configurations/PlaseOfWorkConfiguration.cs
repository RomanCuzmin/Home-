using Accounting.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Infrastructure.Configurations
{
    public class PlaseOfWorkConfiguration : IEntityTypeConfiguration<PlaseOfWork>
    {
        public void Configure(EntityTypeBuilder<PlaseOfWork> builder)
        {
            builder.ToTable("PlaseOfWorks", x =>
            {
                x.HasCheckConstraint("CK_PlaseOfWorks_NotEmpty", "LENGTH(\"Company\") > 0");
                x.HasCheckConstraint("CK_PlaseOfWorks_NotEmpty", "LENGTH(\"Post\") > 0");
            });
            builder.HasKey(x => x.Id)
                   .HasName("PK_PlaseOfWorks");
            builder.Property(x => x.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property(x => x.Company)
                   .HasColumnName("Company")
                   .IsRequired()
                   .HasMaxLength(50);
            builder.Property(x => x.Division)
                   .HasColumnName("Division")
                   .HasMaxLength(50);
            builder.Property(x => x.Post)
                   .HasColumnName("Post")
                   .IsRequired()
                   .HasMaxLength(50);
            builder.HasOne(x => x.User)
                   .WithMany(x => x.PlaseOfWorks)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.PayStubs)
                   .WithOne(x => x.PlaseOfWork)
                   .HasForeignKey(x => x.PlaseOfWorkId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.WorkDays)
                   .WithOne(x => x.PlaseOfWork)
                   .HasForeignKey(x => x.PlaseOfWorkId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}