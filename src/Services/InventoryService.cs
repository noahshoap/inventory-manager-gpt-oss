using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using InventoryService.Commands;
using InventoryService.Interfaces;
using InventoryService.Models;
using Microsoft.AspNetCore.Http;

namespace InventoryService.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repo;

    public InventoryService(IInventoryRepository repo)
    {
        _repo = repo;
    }

    public async Task<InventoryItem> CreateItemAsync(CreateItemCommand cmd)
    {
        var item = new InventoryItem
        {
            Name = cmd.Name,
            Description = cmd.Description,
            Quantity = cmd.Quantity
        };
        await _repo.CreateAsync(item);
        return item;
    }

    public async Task<InventoryItem?> GetItemAsync(string id)
    {
        return await _repo.GetAsync(id);
    }

    public async Task<InventoryItem?> UpdateItemAsync(UpdateItemCommand cmd)
    {
        var existing = await _repo.GetAsync(cmd.Id);
        if (existing == null)
            return null;

        if (cmd.Name != null) existing.Name = cmd.Name;
        if (cmd.Description != null) existing.Description = cmd.Description;
        if (cmd.Quantity.HasValue) existing.Quantity = cmd.Quantity.Value;

        var success = await _repo.UpdateAsync(existing);
        return success ? existing : null;
    }

    public async Task<bool> DeleteItemAsync(DeleteItemCommand cmd)
    {
        return await _repo.DeleteAsync(cmd.Id);
    }

    public async Task<int> UploadInventoryAsync(UploadInventoryCommand cmd)
    {
        // 1. Read the uploaded JSON file
        using var stream = cmd.File.OpenReadStream();
        var items = await JsonSerializer.DeserializeAsync<List<InventoryItem>>(stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (items == null)
            throw new JsonException("Invalid JSON payload");

        // 2. Bulk insert
        return await _repo.BulkInsertAsync(items);
    }
}