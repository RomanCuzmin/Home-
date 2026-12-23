using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;

namespace TheManagementSystem.Domain.Repositories
{
    public interface IReceiptItemRepository
    {
        public Task<List<ReceiptItem>> GetAllReceiptItemsAsync();
        public Task<ReceiptItem?> GetReceiptItemByIdAsync(int id);
        public Task<List<ReceiptItem>> GetReceiptItemsByTagIdAsync(int tagId);
        public Task<List<ReceiptItem>> GetReceiptItemsByReceiptIdAsync(int receiptId);
        public Task<List<ReceiptItem>> GetReceiptItemsByNameAsync(string name);
        public Task<List<ReceiptItem>> GetReceiptItemsByQuantityAsync(decimal  quantity);
        public Task<List<ReceiptItem>> GetReceiptItemsByUnitPriceAsync(decimal totalPrice);
        public Task<List<ReceiptItem>> GetUserReceiptItemsAsync(int userId);
        public Task<ReceiptItem?> GetUserReceiptItemByIdAsync(int id, int userId);
        public Task<List<ReceiptItem>> GetUserReceiptItemsByTagIdAsync(int tagId, int userId);
        public Task<List<ReceiptItem>> GetUserReceiptItemsByReceiptIdAsync(int receiptId, int userId);
        public Task<List<ReceiptItem>> GetUserReceiptItemsByNameAsync(string name, int userId);
        public Task<List<ReceiptItem>> GetUserReceiptItemsByQuantityAsync(decimal quantity, int userId);
        public Task<List<ReceiptItem>> GetUserReceiptItemsByUnitPriceAsync(decimal totalPrice, int userId);
        public Task<List<ReceiptItem>> GetAllReceiptItemsWithLoadDataAsync();
        public Task<ReceiptItem?> GetReceiptItemByIdWithLoadDataAsync(int id);
        public Task<List<ReceiptItem>> GetReceiptItemsByTagIdWithLoadDataAsync(int tagId);
        public Task<List<ReceiptItem>> GetReceiptItemsByReceiptIdWithLoadDataAsync(int receiptId);
        public Task<List<ReceiptItem>> GetReceiptItemsByNameWithLoadDataAsync(string name);
        public Task<List<ReceiptItem>> GetReceiptItemsByQuantityWithLoadDataAsync(decimal quantity);
        public Task<List<ReceiptItem>> GetReceiptItemsByUnitPriceWithLoadDataAsync(decimal totalPrice);
        public Task<List<ReceiptItem>> GetUserReceiptItemsWithLoadDataAsync(int userId);
        public Task<ReceiptItem?> GetUserReceiptItemByIdWithLoadDataAsync(int id, int userId );
        public Task<List<ReceiptItem>> GetUserReceiptItemsByTagIdWithLoadDataAsync(int tagId, int userId);
        public Task<List<ReceiptItem>> GetUserReceiptItemsByReceiptIdWithLoadDataAsync(int receiptId, int userId);
        public Task<List<ReceiptItem>> GetUserReceiptItemsByNameWithLoadDataAsync(string name, int userId);
        public Task<List<ReceiptItem>> GetUserReceiptItemsByQuantityWithLoadDataAsync(decimal quantity, int userId);
        public Task<List<ReceiptItem>> GetUseReceiptItemsByUnitPriceWithLoadDataAsync(decimal totalPrice, int userId);
        public void AddReceiptItem(ReceiptItem itemToAdd);
        public void UpdateReceiptItem(ReceiptItem itemToUpdate);
        public void DeleteReceiptItem(ReceiptItem itemToDelete);
    }
}
