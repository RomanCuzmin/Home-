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
            builder.ToTable("Budgets");
            builder.HasKey(x => x.Id)
                   .HasName("PK_Budgets");
            builder.Property(x => x.Id)
                   .HasColumnName("Id")
                   .UseIdentityColumn();
        }
    }
}
//public int Id { get; set; }
//public decimal PlannedAmount { get; set; }
//public DateOnly StartDate { get; set; }
//public DateOnly EndDate { get; set; }
//public int UserId { get; set; }
//public User User { get; set; }
//public int CategoryId { get; set; }
//public Category Category { get; set; }