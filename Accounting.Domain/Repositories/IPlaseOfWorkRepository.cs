using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;

namespace TheManagementSystem.Domain.Repositories
{
    public interface IPlaseOfWorkRepository
    {
        public Task<List<PlaseOfWork>> GetAllPlaseOfWorksAsync();
        public Task<PlaseOfWork?> GetPlaseOfWorkByIdAsync(int id);
        public Task<List<PlaseOfWork>> GetPlaseOfWorksByCompanyAsync(string company);
        public Task<List<PlaseOfWork>> GetPlaseOfWorksByDivisionAsync(string division);
        public Task<List<PlaseOfWork>> GetPlaseOfWorksByPostAsync(string post);
        public Task<List<PlaseOfWork>> GetUserPlaseOfWorksAsync(int userId);
        public Task<PlaseOfWork?> GetUserPlaseOfWorkByIdAsync(int id, int userId);
        public Task<PlaseOfWork?> GetUserPlaseOfWorkByCompanyAsync(string company, int userId);
        public Task<PlaseOfWork?> GetUserPlaseOfWorkByDivisionAsync(string division, int userId);
        public Task<PlaseOfWork?> GetUserPlaseOfWorkByPostAsync(string post, int userId);
        public Task<List<PlaseOfWork>> GetAllPlaseOfWorksWithLoadDataAsync();
        public Task<PlaseOfWork?> GetPlaseOfWorkByIdWithLoadDataAsync(int id);
        public Task<List<PlaseOfWork>> GetPlaseOfWorksByCompanyWithLoadDataAsync(string company);
        public Task<List<PlaseOfWork>> GetPlaseOfWorksByDivisionWithLoadDataAsync(string division);
        public Task<List<PlaseOfWork>> GetPlaseOfWorksByPostWithLoadDataAsync(string post);
        public Task<List<PlaseOfWork>> GetUserPlaseOfWorksWithLoadDataAsync(int userId);
        public Task<PlaseOfWork?> GetUserPlaseOfWorkByIdWithLoadDataAsync(int id, int userId);
        public Task<PlaseOfWork?> GetUserPlaseOfWorkByCompanyWithLoadDataAsync(string company, int userId);
        public Task<PlaseOfWork?> GetUserPlaseOfWorkByDivisionWithLoadDataAsync(string division, int userId);
        public Task<PlaseOfWork?> GetUserPlaseOfWorkByPostWithLoadDataAsync(string post, int userId);
        public void AddPlaseOfWork(PlaseOfWork plaсeOfWorkToAdd);
        public void UpdatePlaseOfWork(PlaseOfWork plaсeOfWorkToUpdate);
        public void DeletePlaseOfWork(PlaseOfWork plaсeOfWorkToDelete);
    }
}
