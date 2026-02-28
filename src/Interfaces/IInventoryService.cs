using System.Threading.Tasks;
using InventoryService.Commands;
using InventoryService.Models;

namespace InventoryService.Interfaces;

public interface IInventoryService
{
    Task<InventoryItem> CreateItemAsync(CreateItemCommand cmd);
    Task<InventoryItem?> GetItemAsync(string id);
    Task<InventoryItem?> UpdateItemAsync(UpdateItemCommand cmd);
    Task<bool> DeleteItemAsync(DeleteItemCommand cmd);
    Task<int> UploadInventoryAsync(UploadInventoryCommand cmd);
}