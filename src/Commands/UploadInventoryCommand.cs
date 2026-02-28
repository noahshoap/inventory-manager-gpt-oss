using Microsoft.AspNetCore.Http;

namespace InventoryService.Commands;

public record UploadInventoryCommand(IFormFile File);