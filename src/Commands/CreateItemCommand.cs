namespace InventoryService.Commands;

public record CreateItemCommand(string Name, string Description, int Quantity);