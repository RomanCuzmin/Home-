using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;

namespace TheManagementSystem.Domain.Repositories
{
    public interface IPersonalDataRepository
    {
        public Task<List<PersonalData>> GetAllPersonalDataAsync();
        public Task<PersonalData?> GetPersonalDataByIdAsync(int id);
        public Task<List<PersonalData>> GetPersonalDataByNameAsync(string name);
        public Task<List<PersonalData>> GetPersonalDataBySurnameAsync(string surName);
        public Task<List<PersonalData>> GetPersonalDataByPatronymicAsync(string patronymic);
        public Task<PersonalData?> GetUserPersonalDataAsync(int userId);
        public Task<PersonalData?> GetUserPersonalDataByIdAsync(int id, int userId);
        public Task<PersonalData?> GetUserPersonalDataByNameAsync(string name, int userId);
        public Task<PersonalData?> GetUserPersonalDataBySurnameAsync(string surName, int userId);
        public Task<PersonalData?> GetUserPersonalDataByPatronymicAsync(string patronymic, int userId);
        public void AddPersonalData(PersonalData personalDataToAdd);
        public void UpdatePersonalData(PersonalData personalDataToUpdate);
        public void DeletePersonalData(PersonalData personalDataToDelete);
    }
}
