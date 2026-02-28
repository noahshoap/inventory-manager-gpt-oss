namespace InventoryService.Models;

public class InventoryItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();  // Redis key
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; } = 0;
}