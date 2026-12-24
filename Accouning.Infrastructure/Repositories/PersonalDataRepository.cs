using Accouning.Infrastructure;
using Accounting.Domain.Entites;
using Accounting.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace Accounting.Infrastructure.Repositories
{
    public class PersonalDataRepository : IPersonalDataRepository
    {
        private readonly AccountingDbContext _context;
        public PersonalDataRepository(AccountingDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<PersonalData>> GetAllPersonalDataAsync() => await _context.PersonalData.ToListAsync();
        public async Task<PersonalData?> GetPersonalDataByIdAsync(int id) => await _context.PersonalData.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<PersonalData>> GetPersonalDataByNameAsync(string name) => await _context.PersonalData.Where(x => x.Name == name).ToListAsync();
        public async Task<List<PersonalData>> GetPersonalDataBySurnameAsync(string surName) => await _context.PersonalData.Where(x => x.SurName == surName).ToListAsync();
        public async Task<List<PersonalData>> GetPersonalDataByPatronymicAsync(string patronymic) => await _context.PersonalData.Where(x => x.Patronymic == patronymic).ToListAsync();
        public async Task<PersonalData?> GetUserPersonalDataAsync(int userId) => await _context.PersonalData.SingleOrDefaultAsync(x => x.UserId == userId);
        public async Task<PersonalData?> GetUserPersonalDataByIdAsync(int id, int userId) => await _context.PersonalData.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<PersonalData?> GetUserPersonalDataByNameAsync(string name, int userId) => await _context.PersonalData.SingleOrDefaultAsync(x => x.Name == name && x.UserId == userId);
        public async Task<PersonalData?> GetUserPersonalDataBySurnameAsync(string surName, int userId) => await _context.PersonalData.SingleOrDefaultAsync(x => x.SurName == surName && x.UserId == userId);
        public async Task<PersonalData?>GetUserPersonalDataByPatronymicAsync(string patronymic, int userId) => await _context.PersonalData.SingleOrDefaultAsync(x => x.Patronymic == patronymic && x.UserId == userId);
        public void AddPersonalData(PersonalData personalDataToAdd) => _context.PersonalData.Add(personalDataToAdd);
        public void UpdatePersonalData(PersonalData personalDataToUpdate) => _context.PersonalData.Update(personalDataToUpdate);
        public void DeletePersonalData(PersonalData personalDataToDelete) => _context.Remove(personalDataToDelete);
    }
}
