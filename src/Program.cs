using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;
using InventoryService.Interfaces;
using InventoryService.Repositories;
using InventoryService.Services;
using InventoryService.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Redis connection – replace with your own host/port if needed
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    return ConnectionMultiplexer.Connect(
            new ConfigurationOptions{
                EndPoints= { {"your-redis-connection-string-here", 0} },
                User="your-redis-user-here",
                Password="your-redis-password-here"
            }
        );
});

// Register repository, service, and command layer
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IInventoryService, InventoryService.Services.InventoryService>();

builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

var app = builder.Build();

//app.UseSwagger();
//app.UseSwaggerUI();

app.MapInventoryEndpoints();   // Register the minimal API routes

app.Run();