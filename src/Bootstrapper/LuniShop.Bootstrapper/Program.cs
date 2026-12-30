using LuniShop.Module.Cart.Application;
using LuniShop.Module.Cart.Infrastructure;
using LuniShop.Module.Products.Core.Api.Controllers;
using LuniShop.Module.Products.Core.Application;
using LuniShop.Module.Products.Core.Infrastructure;
using LuniShop.Shared.Abstractions;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApplicationPartManager(manager =>
{
    manager.ApplicationParts.Add(new AssemblyPart(typeof(ProductsController).Assembly)); // I need to understand exactly what it does and how it does what it does
});

builder.Services.AddHealthChecks();

builder.Services.AddOpenApi();

// Services registration
var dbConnectionString = builder.Configuration.GetConnectionString("DbConnectionString") ?? "";

ApplicationDependencyInjection.AddMediator(builder.Services);
ApplicationDependencyInjection.AddFluentValidation(builder.Services);

InfrastructureDependencyInjection.AddDbContext(builder.Services, dbConnectionString);
InfrastructureDependencyInjection.AddRepositories(builder.Services);
InfrastructureDependencyInjection.AddQueryServices(builder.Services);
InfrastructureDependencyInjection.AddContracts(builder.Services);

CartApplicationDependencyInjection.AddMediator(builder.Services);
CartApplicationDependencyInjection.AddValidators(builder.Services);

CartInfraDependencyInjection.AddDbContext(builder.Services, dbConnectionString);
CartInfraDependencyInjection.AddRepository(builder.Services);

SharedAbstractionsDependencyInjection.RegisterSharedAbstractions(builder.Services);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks("health");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
