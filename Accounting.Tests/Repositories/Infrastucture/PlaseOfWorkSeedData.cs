using Accouning.Infrastructure;
using Accounting.Domain.Entites;
using Accounting.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;


namespace TheManagementSystem.Tests.Repositories.Infrastructure
{
    internal static class PlaseOfWorkSeedData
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

            var workDays1 = CreateWorkDays(user1, startId: 1);
            var workDays2 = CreateWorkDays(user2, startId: 4);
            var workDays3 = CreateWorkDays(user3, startId: 7);
            var payStubs1 = CreatePayStubs(user1, startId: 1);
            var payStubs2 = CreatePayStubs(user2, startId: 4);
            var payStubs3 = CreatePayStubs(user3, startId: 7);

            var plaseOfWork1 = new PlaseOfWork
            {
                Id = 1,
                Company = "testCompany1",
                Division = "testDivision1",
                Post = "testPost1",
                UserId = user1.Id,
                User = user1,
                PayStubs = payStubs1,
                WorkDays = workDays1,
            };

            var plaseOfWork2 = new PlaseOfWork
            {
                Id = 2,
                Company = "testCompany2",
                Division = "testDivision2",
                Post = "testPost2",
                UserId = user2.Id,
                User = user2,
                PayStubs = payStubs2,
                WorkDays = workDays2,
            };

            var plaseOfWork3 = new PlaseOfWork
            {
                Id = 3,
                Company = "testCompany3",
                Division = "testDivision3",
                Post = "testPost3",
                UserId = user3.Id,
                User = user3,
                PayStubs = payStubs3,
                WorkDays = workDays3,
            };

            await context.Users.AddRangeAsync(user1, user2, user3);
            await context.WorkDays.AddRangeAsync(workDays1);
            await context.WorkDays.AddRangeAsync(workDays2);
            await context.WorkDays.AddRangeAsync(workDays3);
            await context.PayStubs.AddRangeAsync(payStubs1);
            await context.PayStubs.AddRangeAsync(payStubs2);
            await context.PayStubs.AddRangeAsync(payStubs3);
            await context.PlaseOfWorks.AddRangeAsync(plaseOfWork1, plaseOfWork2, plaseOfWork3);
            await context.SaveChangesAsync();
        }

        private static List<WorkDay> CreateWorkDays(User user, int startId) => new()
        {
            new WorkDay { Id = startId , Date = DefaultDate,  HourlyRate = 320, TotalWorkHours = 9, BreakHours = 1, UserId = user.Id, User = user },
            new WorkDay { Id = startId +1, Date = DefaultDate.AddDays(1),  HourlyRate = 320, TotalWorkHours = 9, BreakHours = 1, UserId = user.Id, User = user },
            new WorkDay { Id = startId+ 2, Date = DefaultDate.AddDays(2),  HourlyRate = 320, TotalWorkHours = 9, BreakHours = 1, UserId = user.Id, User = user }
        };

        private static List<PayStub> CreatePayStubs(User user, int startId) => new()
        {
            new PayStub { Id = startId, BaseSalary = 38000, Bonus = 38000, OtherAccruals = 20000, IncomeTax = 13000, PensionContribution = 1000, OtherDeductions = 10000,UserId = user.Id, User = user },
            new PayStub { Id = startId + 1, BaseSalary = 38000, Bonus = 38000, OtherAccruals = 20000, IncomeTax = 13000, PensionContribution = 1000, OtherDeductions = 10000,UserId = user.Id, User = user },
            new PayStub { Id = startId + 2, BaseSalary = 38000, Bonus = 38000, OtherAccruals = 20000, IncomeTax = 13000, PensionContribution = 1000, OtherDeductions = 10000, UserId = user.Id, User = user }
        };

        public static PlaseOfWork CreatePlaseOfWork()
        {
            return new PlaseOfWork
            {
                Id = 100,
                Company = "company",
                Division = "division",
                Post = "post",
            };
        }
    }
}