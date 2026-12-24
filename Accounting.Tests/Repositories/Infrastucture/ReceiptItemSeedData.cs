using Accouning.Infrastructure;
using Accounting.Domain.Entites;
using Accounting.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;


namespace Accounting.Tests.Repositories.Infrastucture
{
    internal static class ReceiptItemSeedData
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

            var tag1 = new Tag
            {
                Id = 1,
                Name = "name1"
            };

            var tag2 = new Tag
            {
                Id = 2,
                Name = "name2"
            };

            var tag3 = new Tag
            {
                Id = 3,
                Name = "name3"
            };

            var receipt1 = new Receipt
            {
                Id = 1,
                Date = DefaultDate,
                StoreName = "storeName1",
                TotalAmount = 100,
                PaymentMethod = PaymentMethod.Cash,
                Notes = "notes1"
            };

            var receipt2 = new Receipt
            {
                Id = 2,
                Date = DefaultDate.AddDays(1),
                StoreName = "storeName2",
                TotalAmount = 200,
                PaymentMethod = PaymentMethod.Card,
                Notes = "notes2"
            };

            var receipt3 = new Receipt
            {
                Id = 3,
                Date = DefaultDate.AddDays(2),
                StoreName = "storeName3",
                TotalAmount = 300,
                PaymentMethod = PaymentMethod.Online,
                Notes = "notes3"
            };

            var receiptItem1 = new ReceiptItem
            {
                Id = 1,
                Name = "testName1",
                Quantity = 1,
                UnitPrice = 100,
                TagId = tag1.Id,
                Tag = tag1,
                UserId = user1.Id,
                User = user1,
                ReceiptId = receipt1.Id,
                Receipt = receipt1
            };

            var receiptItem2 = new ReceiptItem
            {
                Id = 2,
                Name = "testName2",
                Quantity = 2,
                UnitPrice = 200,
                TagId= tag2.Id,
                Tag = tag2,
                UserId = user2.Id,
                User = user2,
                ReceiptId = receipt2.Id,
                Receipt = receipt2
            };

            var reseiptItem3 = new ReceiptItem
            {
                Id = 3,
                Name = "testName3",
                Quantity = 3,
                UnitPrice = 300,
                TagId= tag3.Id,
                Tag= tag3,
                UserId = user3.Id,
                User= user3,
                ReceiptId= receipt3.Id,
                Receipt= receipt3
            };

            await context.Users.AddRangeAsync(user1, user2, user3);
            await context.Tags.AddRangeAsync(tag1, tag2, tag3);
            await context.Receipts.AddRangeAsync(receipt1, receipt2, receipt3);
            await context.ReceiptItems.AddRangeAsync(receiptItem1, receiptItem2, reseiptItem3);
            await context.SaveChangesAsync();
        }

        public static ReceiptItem CreateReceiptItem()
        {
            return new ReceiptItem
            {
                Id = 100,
                Name = "name",
                Quantity = 10,
                UnitPrice = 100
            };
        }
    }
}