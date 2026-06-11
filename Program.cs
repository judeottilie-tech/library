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

//get materials, can filter for genre and material type, excludes materials not in circulation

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

// get one material by id w genre, material type, and checkouts w patron info. for checkout history and material details

app.MapGet("/api/materials/{id}", (LibraryDbContext db, int id) =>
{
    var material = db.Materials
    .Include(m => m.Genre)
    .Include(m => m.MaterialType)
    .Include(m => m.Checkouts)
    .ThenInclude(co => co.Patron)
    .SingleOrDefault(m => m.Id == id);

    if (material == null)
    return Results.NotFound();

    return Results.Ok(MapMaterialWithCheckoutsToDTO(material));
});

// post new materials, creates new material added to the library

app.MapPost("/api/materials", (LibraryDbContext db, MaterialDTO materialDTO) =>
{
    var material = new Material
    {
        MaterialName = materialDTO.MaterialName,
        MaterialTypeId = materialDTO.MaterialTypeId,
        GenreId = materialDTO.GenreId
    };

    db.Materials.Add(material);
    db.SaveChanges();

    return Results.Created($"/api/materials/{material.Id}", MapMaterialToDTO(material));
});


//delete material, sets the material to out of circulation, not actually deleted, excluded from the get tho

app.MapDelete("/api/materials/{id}", (LibraryDbContext db, int id) => 
{
   var material = db.Materials.Find(id);

   if (material == null)
   return Results.NotFound();

   material.OutOfCirculationSince = DateTime.Now;
   db.SaveChanges();

   return Results.NoContent();
});


//get available materials for checkout

app.MapGet("/api/materials/available", (LibraryDbContext db) => 
{
    var materials = db.Materials
    .Where(m => m.OutOfCirculationSince == null)
    .Where(m => m.Checkouts.All(co => co.ReturnDate != null))
    .Include(m => m.MaterialType)
    .ToList();

    return Results.Ok(materials.Select(MapMaterialToDTO)
    .ToList());    
});


//api/checkouts/overdue needs to use CheckoutWithLateFeeDTO

app.Run();

