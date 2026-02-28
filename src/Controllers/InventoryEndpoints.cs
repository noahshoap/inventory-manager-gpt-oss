using System.Threading.Tasks;
using InventoryService.Commands;
using InventoryService.Interfaces;
using InventoryService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace InventoryService.Controllers;

public static class InventoryEndpoints
{
    public static IEndpointRouteBuilder MapInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/inventory")
                      .WithTags("Inventory");

        group.MapPost("/", async (CreateItemCommand cmd, IInventoryService svc) =>
        {
            var created = await svc.CreateItemAsync(cmd);
            return Results.Created($"/inventory/{created.Id}", created);
        });

        group.MapGet("/{id}", async (string id, IInventoryService svc) =>
        {
            var item = await svc.GetItemAsync(id);
            return item == null ? Results.NotFound() : Results.Ok(item);
        });

        group.MapPut("/{id}", async (string id, UpdateItemCommand cmd, IInventoryService svc) =>
        {
            var updated = await svc.UpdateItemAsync(cmd with { Id = id });
            return updated == null ? Results.NotFound() : Results.Ok(updated);
        });

        group.MapDelete("/{id}", async (string id, IInventoryService svc) =>
        {
            var deleted = await svc.DeleteItemAsync(new DeleteItemCommand(id));
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        // Upload inventory from a JSON file
        group.MapPost("/upload", async (IFormFile file, IInventoryService svc) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest("File is missing or empty.");

            var uploaded = await svc.UploadInventoryAsync(new UploadInventoryCommand(file));
            return Results.Ok(new { UploadedCount = uploaded });
        });

        return app;
    }
}