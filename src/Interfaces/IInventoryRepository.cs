using System.Collections.Generic;
using System.Threading.Tasks;
using InventoryService.Models;

namespace InventoryService.Interfaces;

public interface IInventoryRepository
{
    Task<string> CreateAsync(InventoryItem item);
    Task<InventoryItem?> GetAsync(string id);
    Task<bool> UpdateAsync(InventoryItem item);
    Task<bool> DeleteAsync(string id);
    Task<int> BulkInsertAsync(IEnumerable<InventoryItem> items);
}