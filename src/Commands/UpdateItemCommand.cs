namespace InventoryService.Commands;

public record UpdateItemCommand(string Id, string? Name = null, string? Description = null, int? Quantity = null);