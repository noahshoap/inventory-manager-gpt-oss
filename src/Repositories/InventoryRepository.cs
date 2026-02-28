using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using InventoryService.Interfaces;
using InventoryService.Models;
using StackExchange.Redis;
using NRedisStack;
using NRedisStack.Search;

namespace InventoryService.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly IDatabase _db;
    private const string ItemKeyPrefix = "inventory:item:";
    private const string AllIdsSet = "inventory:ids";

    public InventoryRepository(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }

    public async Task<string> CreateAsync(InventoryItem item)
    {
        var key = ItemKeyPrefix + item.Id;
        var hashEntries = new HashEntry[]
        {
            new("Id", item.Id),
            new("Name", item.Name),
            new("Description", item.Description),
            new("Quantity", item.Quantity)
        };
        await _db.HashSetAsync(key, hashEntries);
        await _db.SetAddAsync(AllIdsSet, item.Id);
        return item.Id;
    }

    public async Task<InventoryItem?> GetAsync(string id)
    {
        var key = ItemKeyPrefix + id;
        if (!await _db.KeyExistsAsync(key))
            return null;

        var entries = await _db.HashGetAllAsync(key);
        var dict = new Dictionary<string, string>();
        foreach (var e in entries)
            dict[e.Name] = e.Value;

        return new InventoryItem
        {
            Id = id,
            Name = dict.TryGetValue("Name", out var n) ? n : string.Empty,
            Description = dict.TryGetValue("Description", out var d) ? d : string.Empty,
            Quantity = int.TryParse(dict.TryGetValue("Quantity", out var q) ? q : "0", out var qty) ? qty : 0
        };
    }

    public async Task<bool> UpdateAsync(InventoryItem item)
    {
        var key = ItemKeyPrefix + item.Id;
        if (!await _db.KeyExistsAsync(key))
            return false;

        var hashEntries = new HashEntry[]
        {
            new("Name", item.Name),
            new("Description", item.Description),
            new("Quantity", item.Quantity)
        };
        await _db.HashSetAsync(key, hashEntries);
        return true;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var key = ItemKeyPrefix + id;
        var deleted = await _db.KeyDeleteAsync(key);
        if (deleted)
        {
            await _db.SetRemoveAsync(AllIdsSet, id);
        }
        return deleted;
    }

    public async Task<int> BulkInsertAsync(IEnumerable<InventoryItem> items)
    {
        var tasks = new List<Task>();
        foreach (var item in items)
        {
            tasks.Add(CreateAsync(item));
        }
        await Task.WhenAll(tasks);
        return items.Count();
    }
}