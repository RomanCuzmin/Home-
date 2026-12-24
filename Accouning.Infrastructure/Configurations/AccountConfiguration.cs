using Accounting.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Infrastructure.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");
            builder.HasKey(a => a.Id)
                   .HasName("PK_Accounts");
            builder.Property(x => x.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
            builder.Property(x => x.Name)
                   .HasColumnName("Name")
                   .IsRequired()
                   .HasMaxLength(200);
            builder.Property(x => x.Type)
                   .HasColumnName("Type")
                   .IsRequired()
                   .HasConversion<int>();
            builder.Property(x => x.Currency)
                   .HasColumnName("Currency")
                   .IsRequired()
                   .HasConversion<int>();
            builder.Property(x => x.InitialBalance)
                   .HasColumnName("InitialBalance")
                   .IsRequired()
                   .HasPrecision(18, 2)
                   .HasDefaultValue(0m);
            builder.Ignore(x => x.Balance);
            builder.HasOne(x => x.User)
                   .WithMany(x => x.Accounts)
                   .HasForeignKey(x => x.UserId)
                   .HasConstraintName("FK_Accounts_Users_UserId")
                   .OnDelete(DeleteBehavior.SetNull);
            builder.HasMany(x => x.OutgoingTransactions)
                   .WithOne(x => x.Account)
                   .HasForeignKey(x => x.AccountId)
                   .HasConstraintName("FK_Transactions_AccountId")
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.IncomingTransactions)
                   .WithOne(x => x.ToAccount)
                   .HasForeignKey(x => x.ToAccountId)
                   .HasConstraintName("FK_Transactions_ToAccountId")
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(x => x.PayStubs)
                   .WithOne(x => x.Account)
                   .HasForeignKey(x => x.AccountId)
                   .HasConstraintName("FK_PayStubs_Accounts_AccountId")
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
