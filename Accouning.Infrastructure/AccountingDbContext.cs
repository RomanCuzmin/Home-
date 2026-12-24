
using Accounting.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;

namespace Accouning.Infrastructure
{
    public class AccountingDbContext : DbContext
    {
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Budget> Budgets => Set<Budget>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<WorkDay> WorkDays => Set<WorkDay>();
        public DbSet<Receipt> Receipts => Set<Receipt>();
        public DbSet<ReceiptItem> ReceiptItems => Set<ReceiptItem>();
        public DbSet<PlaseOfWork> PlaseOfWorks => Set<PlaseOfWork>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<PersonalData> PersonalData => Set<PersonalData>();
        public DbSet<PayStub> PayStubs => Set<PayStub>();

        public AccountingDbContext(DbContextOptions<AccountingDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AccountingDbContext).Assembly);
        }
    }
}