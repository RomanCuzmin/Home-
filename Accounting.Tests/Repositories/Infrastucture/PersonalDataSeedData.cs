using Accouning.Infrastructure;
using Accounting.Domain.Entites;
using Accounting.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;


namespace Accounting.Tests.Repositories.Infrastucture
{
    internal static class PersonalDataSeedData
    {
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
                NotificationType= NotificationType.All
            };

            var personalData1 = new PersonalData
            {
                Id = 1,
                Name = "testName1",
                SurName = "testSurName1",
                Patronymic = "testPatronymic1",
                UserId = user1.Id,
                User = user1,
            };

            var personalData2 = new PersonalData
            {
                Id = 2,
                Name = "testName2",
                SurName = "testSurName2",
                Patronymic = "testPatronymic2",
                UserId = user1.Id,
                User = user1,
            };

            var personalData3 = new PersonalData
            {
                Id = 3,
                Name = "testName3",
                SurName = "testSurName3",
                Patronymic = "testPatronymic3",
                UserId = user3.Id,
                User = user3
            };

            await context.Users.AddRangeAsync(user1, user2, user3);
            await context.PersonalData.AddRangeAsync(personalData1, personalData2, personalData3);
            await context.SaveChangesAsync();
        }

        public static PersonalData CreatePersonalData()
        {
            return new PersonalData
            {
                Id = 100,
                Name = "testName100",
                SurName = "testSurName100",
                Patronymic = "testPatronymic100"
            };
        }
    }
}