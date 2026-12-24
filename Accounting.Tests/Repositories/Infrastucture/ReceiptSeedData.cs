using Accouning.Infrastructure;
using Accounting.Domain.Entites;
using Accounting.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Tests.Repositories.Infrastucture
{
    internal static class ReceiptSeedData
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

            var items1 = CreateItems(user1, startId: 1);
            var items2 = CreateItems(user2, startId: 4);
            var items3 = CreateItems(user3, startId: 7);

            var receipt1 = new Receipt
            {
                Id = 1,
                Date = DefaultDate,
                StoreName = "testName1",
                TotalAmount = 1400,
                PaymentMethod = PaymentMethod.Cash,
                Notes = "testNotes1",
                UserId = user1.Id,
                User = user1,
                CategoryId = category1.Id,
                Category = category1,
                Items = items1
            };

            var receipt2 = new Receipt
            {
                Id = 2,
                Date = DefaultDate.AddDays(1),
                StoreName = "testName2",
                TotalAmount = 1400,
                PaymentMethod = PaymentMethod.Card,
                Notes = "testNotes2",
                UserId = user2.Id,
                User = user2,
                CategoryId = category2.Id,
                Category = category2,
                Items = items2
            };

            var receipt3 = new Receipt
            {
                Id = 3,
                Date = DefaultDate.AddDays(2),
                StoreName = "testName3",
                TotalAmount = 1400,
                PaymentMethod = PaymentMethod.Online,
                Notes = "testNotes3",
                UserId = user3.Id,
                User = user3,
                CategoryId = category3.Id,
                Category = category3,
                Items = items3
            };

            await context.Users.AddRangeAsync(user1, user2, user3);
            await context.Categories.AddRangeAsync(category1, category2, category3);
            await context.ReceiptItems.AddRangeAsync(items1);
            await context.ReceiptItems.AddRangeAsync(items2);
            await context.ReceiptItems.AddRangeAsync(items3);
            await context.Receipts.AddRangeAsync(receipt1, receipt2, receipt3);
            await context.SaveChangesAsync();
        }

        private static List<ReceiptItem> CreateItems(User user, int startId) => new()
        {
            new ReceiptItem { Id = startId, Name = "name1", Quantity = 1, UnitPrice = 100 },
            new ReceiptItem { Id = startId + 1, Name = "name2", Quantity = 2, UnitPrice = 200 },
            new ReceiptItem { Id = startId + 2, Name = "name3", Quantity = 3, UnitPrice = 300 }
        };

        public static Receipt CreateNewReceipt()
        {
            return new Receipt
            {
                Id = 100,
                Date = DefaultDate,
                StoreName = "name",
                TotalAmount = 1400,
                PaymentMethod = PaymentMethod.Online,
                Notes = "notes",
            };
        }
    }
}
