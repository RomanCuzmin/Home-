using Accounting.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Infrastructure.Configurations
{
    public class PersonalDataConfiguration : IEntityTypeConfiguration<PersonalData>
    {
        public void Configure(EntityTypeBuilder<PersonalData> builder)
        {
            builder.ToTable("PersonalData", x =>
            {
                x.HasCheckConstraint("CK_PersonalData_NotEmpty", "LENGTH(\"Name\") > 0");
                x.HasCheckConstraint("CK_PersonalData_NotEmpty", "LENGTH(\"Surnaame\"), > 0");
            });
            builder.HasKey(x => x.Id)
                   .HasName("PK_PersonalData");
            builder.Property(x => x.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property(x => x.Name)
                   .HasColumnName("Name")
                   .IsRequired()
                   .HasMaxLength(50);
            builder.Property(x => x.Surname)
                   .HasColumnName("Surname")
                   .IsRequired()
                   .HasMaxLength(50);
            builder.Property(x => x.Patronymic)
                   .HasColumnName("Patronymic")
                   .HasMaxLength(50);
            builder.HasOne(x => x.User)
                   .WithOne(x => x.PersonalData)
                   .HasForeignKey<PersonalData>(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}