using Accouning.Infrastructure;
using Accounting.Domain.Entites;
using Accounting.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using Transaction = Accounting.Domain.Entites.Transaction;
namespace Accounting.Tests.Repositories.Infrastucture
{
    internal static class AccountSeedData
    {
        private static readonly DateOnly DefaultDate = new(2025, 4, 17);

        public static async Task DefaultAsync(AccountingDbContext context)
        {
            var user1 = new User
            {
                Id = 1,
                Email = "user1@email.com",
                Password = "password",
                PhoneNumber = "8920069697900",
                NotificationType = NotificationType.All
            };

            var user2 = new User
            {
                Id = 2,
                Email = "user2@email.com",
                Password = "password2",
                PhoneNumber = "892300797900",
                NotificationType = NotificationType.All
            };

            var transactions1 = CreateTransactions(user1, startId: 1);
            var transactions2 = CreateTransactions(user2, startId: 4);

            var account1 = new Account
            {
                Id = 1,
                Name = "account1",
                InitialBalance = 0,
                Currency = Currency.RUB,
                Type = AccountType.BankAccount,
                OutgoingTransactions = transactions1,
                UserId = user1.Id,
                User = user1
            };

            var account2 = new Account
            {
                Id = 2,
                Name = "account2",
                InitialBalance = 0,
                Currency = Currency.RUB,
                Type = AccountType.BankAccount,
                OutgoingTransactions = transactions1,
                UserId = user1.Id,
                User = user1
            };

            var account3 = new Account
            {
                Id = 3,
                Name = "account3",
                InitialBalance = 0,
                Currency = Currency.USD,
                Type = AccountType.Cash,
                OutgoingTransactions = transactions2,
                UserId = user2.Id,
                User = user2
            };

            await context.Users.AddRangeAsync(user1, user2);
            await context.Transactions.AddRangeAsync(transactions1);
            await context.Transactions.AddRangeAsync(transactions2);
            await context.Accounts.AddRangeAsync(account1, account2, account3);
            await context.SaveChangesAsync();
        }

        private static List<Transaction> CreateTransactions(User user, int startId) => new()
        {
            new Transaction { Id = startId,     Amount = 100, Date = DefaultDate, Description = "description", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
            new Transaction { Id = startId + 1, Amount = 100, Date = DefaultDate, Description = "description", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
            new Transaction { Id = startId + 2, Amount = 100, Date = DefaultDate, Description = "description", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
        };

        public static Account CreateNewAccount()
        {
            return new Account
            {
                Id = 100,
                Name = $"account100",
                InitialBalance = 0m,
                Currency = Currency.USD,
                Type = AccountType.Cash
            };
        }
    }
}
