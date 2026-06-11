using Library.Models.DTOs;
using Library.Models;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
builder.Services.AddNpgsql<LibraryDbContext>(builder.Configuration["LibraryDbConnectionString"]);

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//get materials

app.MapGet("/api/materials", (LibraryDbContext db, int? genreId, int? materialTypeId) =>
{
    var materials = db.Materials
        .Where(m => m.OutOfCirculationSince == null)
        .Where(m => genreId == null || m.GenreId == genreId)
        .Where(m => materialTypeId == null || m.MaterialTypeId == materialTypeId)
        .Include(m => m.Genre)
        .Include(m => m.MaterialType)
        .ToList();

    return Results.Ok(materials.Select(MapMaterialToDTO).ToList());
});

// get one material by id w Genre, MaterialType, Checkouts, and Patron per checkout



// post new materials

//api/checkouts/overdue needs to use CheckoutWithLateFeeDTO

app.Run();

