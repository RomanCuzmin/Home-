using Accouning.Infrastructure;
using Accounting.Domain.Entites;
using Accounting.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Tests.Repositories.Infrastucture
{
    internal static class TagSeedData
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

            var user3 = new User
            {
                Id = 3,
                Email = "user3@email.com",
                Password = "password3",
                PhoneNumber = "892400898900",
                NotificationType = NotificationType.All
            };

            var category1 = new Category
            {
                Id = 1,
                Name = "incomeCategory",
                Type = TransactionType.Income,
            };

            var category2 = new Category
            {
                Id = 2,
                Name = "trancferCategory",
                Type = TransactionType.Transfer,
            };

            var category3 = new Category
            {
                Id = 3,
                Name = "incomeCategory",
                Type = TransactionType.Income,
            };

            var items1 = CreateReceiptItems(user1, startId: 1);
            var items2 = CreateReceiptItems(user2, startId: 4);
            var items3 = CreateReceiptItems(user3, startId: 7);
            var transaction1 = CreateTransactions(user1, startId: 1);
            var transaction2 = CreateTransactions(user2, startId: 4);
            var transaction3 = CreateTransactions(user3, startId: 7);

            var tag1 = new Tag
            {
                Id = 1,
                Name = "testName1",
                UserId = user1.Id,
                User = user1,
                CategoryId = category1.Id,
                Category = category1,
                ReceiptItems = items1,
                Transactions = transaction1,
            };

            var tag2 = new Tag
            {
                Id = 2,
                Name = "testName2",
                UserId = user2.Id,
                User = user2,
                CategoryId = category2.Id,
                Category = category2,
                ReceiptItems = items2,
                Transactions = transaction2,
            };

            var tag3 = new Tag
            {
                Id = 3,
                Name = "testName3",
                UserId = user3.Id,
                User = user3,
                CategoryId = category3.Id,
                Category = category3,
                ReceiptItems = items3,
                Transactions = transaction3,
            };

            await context.Users.AddRangeAsync(user1, user2, user3);
            await context.Categories.AddRangeAsync(category1, category2, category3);
            await context.ReceiptItems.AddRangeAsync(items1);
            await context.ReceiptItems.AddRangeAsync(items2);
            await context.ReceiptItems.AddRangeAsync(items3);
            await context.Transactions.AddRangeAsync(transaction1);
            await context.Transactions.AddRangeAsync(transaction2);
            await context.Transactions.AddRangeAsync(transaction3);
            await context.Tags.AddRangeAsync(tag1, tag2, tag3);
            await context.SaveChangesAsync();
        }

        private static List<Transaction> CreateTransactions(User user, int startId) => new()
        {
            new Transaction { Id = startId,     Amount = 100, Date = DefaultDate, Description = "description", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
            new Transaction { Id = startId + 1, Amount = 100, Date = DefaultDate, Description = "description", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
            new Transaction { Id = startId + 2, Amount = 100, Date = DefaultDate, Description = "description", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
        };

        private static List<ReceiptItem> CreateReceiptItems(User user, int startId) => new()
        {
            new ReceiptItem { Id = startId, Name = "name1", Quantity = 1, UnitPrice = 100 },
            new ReceiptItem { Id = startId + 1, Name = "name2", Quantity = 2, UnitPrice = 200 },
            new ReceiptItem { Id = startId + 2, Name = "name3", Quantity = 3, UnitPrice = 300 }
        };

        public static Tag CreateNewTag()
        {
            return new Tag
            {
                Id = 100,
                Name = "name",
            };
        }
    }
}
