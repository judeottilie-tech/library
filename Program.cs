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
    return db.Materials
    .Where(
        m => m.OutOfCirculationSince == null
    )
    .Where(
        m => genreId == null || m.GenreId == genreId
    )
    .Where(
        m => materialTypeId == null || m.MaterialTypeId == materialTypeId
    )
    .Include(
        m => m.Genre
    )
    .Include(
        m => m.MaterialType
    )
    .Select(
        m => new MaterialDTO
        {
            Id = m.Id,
            MaterialName = m.MaterialName,
            MaterialTypeId = m.MaterialTypeId,
            MaterialType = new MaterialTypeDTO
            {
                Id = m.MaterialType.Id,
                Name = m.MaterialName,
                CheckoutDays = m.MaterialType.CheckoutDays
            },
            GenreId = m.GenreId,
            Genre = new GenreDTO
            {
                Id = m.Genre.Id,
                Name = m.Genre.Name
            },
            OutOfCirculationSince = m.OutOfCirculationSince
        })
    .ToList();
});

// get one material by id w Genre, MaterialType, Checkouts, and Patron per checkout

app.MapGet("/api/materials/{id}", (LibraryDbContext db, int id) =>
{
    var material = db.Materials
    .Include(
        m => m.Genre
    )
    .Include(
        m => m.MaterialType
    )
    .Include(
        m => m.Checkouts
    )
    .ThenInclude(
        co => co.Patron
    )
    .SingleOrDefault(
        m => m.Id == id
    );

    if (material == null) return Results.NotFound();

    return Results.Ok(new MaterialDTO
    {
        Id = material.Id,
        MaterialName = material.MaterialName,
        MaterialTypeId = material.MaterialTypeId,
        MaterialType = new MaterialTypeDTO
        {
            Id = material.MaterialType.Id,
            Name = material.MaterialType.Name,
            CheckoutDays = material.MaterialType.CheckoutDays
        },
        GenreId = material.GenreId,
        Genre = new GenreDTO
        {
            Id = material.Genre.Id,
            Name = material.Genre.Name
        },
        OutOfCirculationSince = material.OutOfCirculationSince,
        Checkouts = material.Checkouts
        .Select(
            co => new CheckoutDTO
            {
                Id = co.Id,
                MaterialId = co.MaterialId,
                PatronId = co.PatronId,
                Patron = new PatronDTO
                {
                    Id = co.Patron.Id,
                    FirstName = co.Patron.FirstName,
                    LastName = co.Patron.LastName,
                    Address = co.Patron.Address,
                    Email = co.Patron.Email,
                    IsActive = co.Patron.IsActive
                },
                CheckoutDate = co.CheckoutDate,
                ReturnDate = co.ReturnDate,
                Paid = co.Paid
            }).ToList()
    });
});

// post new materials



app.Run();

