using Accouning.Infrastructure;
using Accounting.Domain.Entites;
using Accounting.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace Accounting.Infrastructure.Repositories
{
    public class ReceiptItemRepository : IReceiptItemRepository
    {
        private readonly AccountingDbContext _context;
        public ReceiptItemRepository(AccountingDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<ReceiptItem>> GetAllReceiptItemsAsync() => await _context.ReceiptItems.ToListAsync();
        public async Task<ReceiptItem?> GetReceiptItemByIdAsync(int id) => await _context.ReceiptItems.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<ReceiptItem>> GetReceiptItemsByTagIdAsync(int tagId) => await _context.ReceiptItems.Where(x => x.TagId == tagId).ToListAsync();
        public async Task<List<ReceiptItem>> GetReceiptItemsByReceiptIdAsync(int receiptId) => await _context.ReceiptItems.Where(x => x.ReceiptId == receiptId).ToListAsync();
        public async Task<List<ReceiptItem>> GetReceiptItemsByNameAsync(string name) => await _context.ReceiptItems.Where(x => x.Name == name).ToListAsync();
        public async Task<List<ReceiptItem>> GetReceiptItemsByUnitPriceAsync(decimal unitPrice) => await _context.ReceiptItems.Where(x => x.UnitPrice == unitPrice).ToListAsync();
        public async Task<List<ReceiptItem>> GetReceiptItemsByQuantityAsync(decimal quantity) => await _context.ReceiptItems.Where(x => x.Quantity == quantity).ToListAsync();
        public async Task<List<ReceiptItem>> GetUserReceiptItemsAsync(int userId) => await _context.ReceiptItems.Where(x => x.UserId == userId).ToListAsync();
        public async Task<ReceiptItem?> GetUserReceiptItemByIdAsync(int id, int userId) => await _context.ReceiptItems.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<ReceiptItem>> GetUserReceiptItemsByTagIdAsync(int tagId, int  userId) => await _context.ReceiptItems.Where(x => x.TagId == tagId && x.UserId == userId).ToListAsync();
        public async Task<List<ReceiptItem>> GetUserReceiptItemsByReceiptIdAsync(int receiptId, int userId) => await _context.ReceiptItems.Where(x => x.ReceiptId == receiptId && x.UserId == userId).ToListAsync();
        public async Task<List<ReceiptItem>> GetUserReceiptItemsByNameAsync(string name, int userId) => await _context.ReceiptItems.Where(x => x.Name == name && x.UserId == userId).ToListAsync();
        public async Task<List<ReceiptItem>> GetUserReceiptItemsByUnitPriceAsync(decimal unitPrice, int userId) => await _context.ReceiptItems.Where(x => x.UnitPrice == unitPrice && x.UserId == userId).ToListAsync();
        public async Task<List<ReceiptItem>> GetUserReceiptItemsByQuantityAsync(decimal quantity, int userId) => await _context.ReceiptItems.Where(x => x.Quantity == quantity && x.UserId == userId).ToListAsync();

        public async Task<List<ReceiptItem>> GetAllReceiptItemsWithLoadDataAsync() => await _context.ReceiptItems
                                                                                                    .Include(x => x.Tag)
                                                                                                    .Include(x => x.Receipt)
                                                                                                    .ToListAsync();
        public async Task<ReceiptItem?> GetReceiptItemByIdWithLoadDataAsync(int id) => await _context.ReceiptItems
                                                                                                     .Include(x => x.Tag)
                                                                                                     .Include(x => x.Receipt)
                                                                                                     .SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<ReceiptItem>> GetReceiptItemsByTagIdWithLoadDataAsync(int tagId) => await _context.ReceiptItems
                                                                                                                 .Include(x => x.Tag)
                                                                                                                 .Include(x => x.Receipt)
                                                                                                                 .Where(x => x.TagId == tagId)
                                                                                                                 .ToListAsync();
        public async Task<List<ReceiptItem>> GetReceiptItemsByReceiptIdWithLoadDataAsync(int receiptId) => await _context.ReceiptItems
                                                                                                                         .Include(x => x.Tag)
                                                                                                                         .Include(x => x.Receipt)
                                                                                                                         .Where(x => x.ReceiptId == receiptId)
                                                                                                                         .ToListAsync();
        public async Task<List<ReceiptItem>> GetReceiptItemsByNameWithLoadDataAsync(string name) => await _context.ReceiptItems
                                                                                                                  .Include(x => x.Tag)
                                                                                                                  .Include(x => x.Receipt)
                                                                                                                  .Where(x => x.Name == name)
                                                                                                                  .ToListAsync();
        public async Task<List<ReceiptItem>> GetReceiptItemsByUnitPriceWithLoadDataAsync(decimal unitPrice) => await _context.ReceiptItems
                                                                                                                             .Include(x => x.Tag)
                                                                                                                             .Include(x => x.Receipt)
                                                                                                                             .Where(x => x.UnitPrice == unitPrice)
                                                                                                                             .ToListAsync();
        public async Task<List<ReceiptItem>> GetReceiptItemsByQuantityWithLoadDataAsync(decimal quantity) => await _context.ReceiptItems
                                                                                                                           .Include(x => x.Tag)
                                                                                                                           .Include(x => x.Receipt)
                                                                                                                           .Where(x => x.Quantity == quantity)
                                                                                                                           .ToListAsync();
        public async Task<List<ReceiptItem>> GetUserReceiptItemsWithLoadDataAsync(int userId) => await _context.ReceiptItems
                                                                                                               .Include(x => x.Tag)
                                                                                                               .Include(x => x.Receipt)
                                                                                                               .Where(x => x.UserId == userId)
                                                                                                               .ToListAsync();
        public async Task<ReceiptItem?> GetUserReceiptItemByIdWithLoadDataAsync(int id, int userId) => await _context.ReceiptItems
                                                                                                                     .Include(x => x.Tag)
                                                                                                                     .Include(x => x.Receipt)
                                                                                                                     .SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<ReceiptItem>> GetUserReceiptItemsByTagIdWithLoadDataAsync(int tagId, int userId) => await _context.ReceiptItems
                                                                                                                                 .Include(x => x.Tag)
                                                                                                                                 .Include(x => x.Receipt)
                                                                                                                                 .Where(x => x.TagId == tagId && x.UserId == userId)
                                                                                                                                 .ToListAsync();
        public async Task<List<ReceiptItem>> GetUserReceiptItemsByReceiptIdWithLoadDataAsync(int receiptId, int userId) => await _context.ReceiptItems
                                                                                                                                         .Include(x => x.Tag)
                                                                                                                                         .Include(x => x.Receipt)
                                                                                                                                         .Where(x => x.ReceiptId == receiptId && x.UserId == userId)
                                                                                                                                         .ToListAsync();
        public async Task<List<ReceiptItem>> GetUserReceiptItemsByNameWithLoadDataAsync(string name, int userId) => await _context.ReceiptItems
                                                                                                                                  .Include(x => x.Tag)
                                                                                                                                  .Include(x => x.Receipt)
                                                                                                                                  .Where(x => x.Name == name && x.UserId == userId)
                                                                                                                                  .ToListAsync();
        public async Task<List<ReceiptItem>> GetUseReceiptItemsByUnitPriceWithLoadDataAsync(decimal unitPrice, int userId) => await _context.ReceiptItems
                                                                                                                                            .Include(x => x.Tag)
                                                                                                                                            .Include(x => x.Receipt)
                                                                                                                                            .Where(x => x.UnitPrice == unitPrice && x.UserId == userId)
                                                                                                                                            .ToListAsync();
        public async Task<List<ReceiptItem>> GetUserReceiptItemsByQuantityWithLoadDataAsync(decimal quantity, int userId) => await _context.ReceiptItems
                                                                                                                                           .Include(x => x.Tag)
                                                                                                                                           .Include(x => x.Receipt)
                                                                                                                                           .Where(x => x.Quantity == quantity && x.UserId == userId)
                                                                                                                                           .ToListAsync();
        public void AddReceiptItem(ReceiptItem itemToAdd) => _context.ReceiptItems.Add(itemToAdd);
        public void UpdateReceiptItem(ReceiptItem itemToUpdate) => _context.ReceiptItems.Update(itemToUpdate);
        public void DeleteReceiptItem(ReceiptItem itemToDelete) => _context.ReceiptItems.Remove(itemToDelete);
    }
}
