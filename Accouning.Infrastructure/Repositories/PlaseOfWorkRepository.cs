using Accouning.Infrastructure;
using Accounting.Domain.Entites;
using Accounting.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace TheManagemmentSystem.Infrastructure.Repositories
{
    public class PlaseOfWorkRepository : IPlaseOfWorkRepository
    {
        private readonly AccountingDbContext _context;
        public PlaseOfWorkRepository(AccountingDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<PlaseOfWork>> GetAllPlaseOfWorksAsync() => await _context.PlaseOfWorks.ToListAsync();
        public async Task<PlaseOfWork?> GetPlaseOfWorkByIdAsync(int id) => await _context.PlaseOfWorks.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<PlaseOfWork>> GetPlaseOfWorksByCompanyAsync(string company) => await _context.PlaseOfWorks.Where(x => x.Company == company).ToListAsync();
        public async Task<List<PlaseOfWork>> GetPlaseOfWorksByDivisionAsync(string division) => await _context.PlaseOfWorks.Where(x => x.Division == division).ToListAsync();
        public async Task<List<PlaseOfWork>> GetPlaseOfWorksByPostAsync(string post) => await _context.PlaseOfWorks.Where(x => x.Post == post).ToListAsync();
        public async Task<List<PlaseOfWork>> GetUserPlaseOfWorksAsync(int userId) => await _context.PlaseOfWorks.Where( x=> x.UserId == userId).ToListAsync();
        public async Task<PlaseOfWork?> GetUserPlaseOfWorkByIdAsync(int id, int userId) => await _context.PlaseOfWorks.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<PlaseOfWork?> GetUserPlaseOfWorkByCompanyAsync(string company, int userId) => await _context.PlaseOfWorks.SingleOrDefaultAsync(x => x.Company == company && x.UserId == userId);
        public async Task<PlaseOfWork?> GetUserPlaseOfWorkByDivisionAsync(string division, int userId) => await _context.PlaseOfWorks.SingleOrDefaultAsync(x => x.Division == division && x.UserId == userId);
        public async Task<PlaseOfWork?> GetUserPlaseOfWorkByPostAsync(string post, int userId) => await _context.PlaseOfWorks.SingleOrDefaultAsync(x => x.Post == post && x.UserId == userId);
        public async Task<List<PlaseOfWork>> GetAllPlaseOfWorksWithLoadDataAsync() => await _context.PlaseOfWorks
                                                                                                    .Include(x => x.WorkDays)
                                                                                                    .Include(x => x.PayStubs)
                                                                                                    .ToListAsync();
        public async Task<PlaseOfWork?> GetPlaseOfWorkByIdWithLoadDataAsync(int id) => await _context.PlaseOfWorks
                                                                                                     .Include(x => x.WorkDays)
                                                                                                     .Include(x => x.PayStubs)
                                                                                                     .SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<PlaseOfWork>> GetPlaseOfWorksByCompanyWithLoadDataAsync(string company) => await _context.PlaseOfWorks
                                                                                                                        .Include(x => x.WorkDays)
                                                                                                                        .Include(x => x.PayStubs)
                                                                                                                        .Where(x => x.Company == company)
                                                                                                                        .ToListAsync();   
        public async Task<List<PlaseOfWork>> GetPlaseOfWorksByDivisionWithLoadDataAsync(string division) => await _context.PlaseOfWorks
                                                                                                                          .Include(x => x.WorkDays)
                                                                                                                          .Include(x => x.PayStubs)
                                                                                                                          .Where(x => x.Division == division)
                                                                                                                          .ToListAsync();
        public async Task<List<PlaseOfWork>> GetPlaseOfWorksByPostWithLoadDataAsync(string post) => await _context.PlaseOfWorks
                                                                                                                  .Include(x => x.WorkDays)
                                                                                                                  .Include(x => x.PayStubs)
                                                                                                                  .Where(x => x.Post == post)
                                                                                                                  .ToListAsync();
        public async Task<List<PlaseOfWork>> GetUserPlaseOfWorksWithLoadDataAsync(int userId) => await _context.PlaseOfWorks
                                                                                                               .Include(x => x.WorkDays)
                                                                                                               .Include(x => x.PayStubs)
                                                                                                               .Where(x => x.UserId == userId)
                                                                                                               .ToListAsync();
        public async Task<PlaseOfWork?> GetUserPlaseOfWorkByIdWithLoadDataAsync(int id, int userId) => await _context.PlaseOfWorks
                                                                                                                     .Include(x => x.WorkDays)
                                                                                                                     .Include(x => x.PayStubs)
                                                                                                                     .SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<PlaseOfWork?> GetUserPlaseOfWorkByCompanyWithLoadDataAsync(string company, int userId) => await _context.PlaseOfWorks
                                                                                                                                  .Include(x => x.WorkDays)
                                                                                                                                  .Include(x => x.PayStubs)
                                                                                                                                  .SingleOrDefaultAsync(x => x.Company == company && x.UserId == userId);
        public async Task<PlaseOfWork?> GetUserPlaseOfWorkByDivisionWithLoadDataAsync(string division, int userId) => await _context.PlaseOfWorks
                                                                                                                                    .Include(x => x.WorkDays)
                                                                                                                                    .Include(x => x.PayStubs)
                                                                                                                                    .SingleOrDefaultAsync(x => x.Division == division && x.UserId == userId);
        public async Task<PlaseOfWork?> GetUserPlaseOfWorkByPostWithLoadDataAsync(string post, int userId) => await _context.PlaseOfWorks
                                                                                                                            .Include(x => x.WorkDays)
                                                                                                                            .Include(x => x.PayStubs)
                                                                                                                            .SingleOrDefaultAsync(x => x.Post == post && x.UserId == userId);
        public void AddPlaseOfWork(PlaseOfWork plaсeOfWorkToAdd) => _context.PlaseOfWorks.Add(plaсeOfWorkToAdd);
        public void UpdatePlaseOfWork(PlaseOfWork plaсeOfWorkToUpdate) => _context.Update(plaсeOfWorkToUpdate);
        public void DeletePlaseOfWork(PlaseOfWork plaсeOfWorkToDelete) => _context.PlaseOfWorks.Remove(plaсeOfWorkToDelete);
    }
}
