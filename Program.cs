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

//maps material model to a materialDTO for api responses, includes genre and materialtype

static MaterialDTO MapMaterialToDTO(Material material)
{
    return new MaterialDTO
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
        OutOfCirculationSince = material.OutOfCirculationSince
    };
}

//maps material model w checkouts to DTO, includes checkout history

static MaterialDTO MapMaterialWithCheckoutsToDTO(Material material)
{
    return new MaterialDTO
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
        Checkouts = material.Checkouts.Select(MapCheckoutToDTO).ToList()
    };
}

static CheckoutDTO MapCheckoutToDTO(Checkout checkout)
{
    return new CheckoutDTO
    {
        Id = checkout.Id,
        MaterialId = checkout.MaterialId,
        PatronId = checkout.PatronId,
        Patron = new PatronDTO
        {
            Id = checkout.Patron.Id,
            FirstName = checkout.Patron.FirstName,
            LastName = checkout.Patron.LastName,
            Address = checkout.Patron.Address,
            Email = checkout.Patron.Email,
            IsActive = checkout.Patron.IsActive
        },
        CheckoutDate = checkout.CheckoutDate,
        ReturnDate = checkout.ReturnDate,
        Paid = checkout.Paid
    };
}
//maps checkout model to checkoutwlatefee DTO, for overdue checkouts
static CheckoutWithLateFeeDTO MapCheckoutWithLateFeeToDTO(Checkout checkout)
{
    return new CheckoutWithLateFeeDTO
    {
        Id = checkout.Id,
        MaterialId = checkout.MaterialId,
        Material = MapMaterialToDTO(checkout.Material),
        PatronId = checkout.PatronId,
        Patron = new PatronDTO
        {
            Id = checkout.Patron.Id,
            FirstName = checkout.Patron.FirstName,
            LastName = checkout.Patron.LastName,
            Address = checkout.Patron.Address,
            Email = checkout.Patron.Email,
            IsActive = checkout.Patron.IsActive
        },
        CheckoutDate = checkout.CheckoutDate,
        ReturnDate = checkout.ReturnDate,
        Paid = checkout.Paid
    };
}
//if checkout is included, mapped to checkout with late fee dto and late fee calculation is available
static PatronDTO MapPatronToDTO(Patron patron)
{
    return new PatronDTO
    {
        Id = patron.Id,
        FirstName = patron.FirstName,
        LastName = patron.LastName,
        Address = patron.Address,
        Email = patron.Email,
        IsActive = patron.IsActive,
        Checkouts = patron.Checkouts?.Select(co => new CheckoutWithLateFeeDTO
        {
            Id = co.Id,
            MaterialId = co.MaterialId,
            Material = MapMaterialToDTO(co.Material),
            PatronId = co.PatronId,
            CheckoutDate = co.CheckoutDate,
            ReturnDate = co.ReturnDate,
            Paid = co.Paid
        }).ToList()
    };
}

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
    {
        return Results.NotFound();
    }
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
   {
    return Results.NotFound();
   }
   material.OutOfCirculationSince = DateTime.Now;
   db.SaveChanges();

   return Results.NoContent();
});


//get available materials for checkout, uses .All linq method to check that all checkouts have a return date

app.MapGet("/api/materials/available", (LibraryDbContext db) => 
{
    var materials = db.Materials
    .Where(m => m.OutOfCirculationSince == null)
    .Where(m => m.Checkouts.All(co => co.ReturnDate != null))
    .Include(m => m.Genre)
    .Include(m => m.MaterialType)
    .ToList();

    return Results.Ok(materials.Select(MapMaterialToDTO)
    .ToList());    
});


//get materialtypes

app.MapGet("/api/materialtypes", (LibraryDbContext db) =>
{
    var types = db.MaterialTypes.ToList();
    return Results.Ok(types.Select(mt => new MaterialTypeDTO
    {
        Id = mt.Id,
        Name = mt.Name,
        CheckoutDays = mt.CheckoutDays
    })
    .ToList());
});

//get genres, for the dropdown menus in the form for editing and creating materials

app.MapGet("/api/genres", (LibraryDbContext db) =>
{
    var genres = db.Genres.ToList();
    return Results.Ok(genres.Select(g => new GenreDTO
    {
        Id = g.Id,
        Name = g.Name,
    })
    .ToList());
});

//get patrons, active n inactive

app.MapGet("/api/patrons", (LibraryDbContext db) =>
{
    var patrons = db.Patrons.ToList();
    return Results.Ok(patrons.Select(p => new PatronDTO
    {
        Id = p.Id,
        FirstName = p.FirstName,
        LastName = p.LastName,
        Address = p.Address,
        Email = p.Email,
        IsActive = p.IsActive
    })
    .ToList());
});

//get a patron by their id w their checkout history and calculated balance, includes all checkouts w material details and late fees. balance calculated from unpaid late fees

app.MapGet("/api/patrons/{id}", (LibraryDbContext db, int id) =>
{
    var patron = db.Patrons
    .Include(p => p.Checkouts)
    .ThenInclude(co => co.Material)
    .ThenInclude(m => m.MaterialType)
    .SingleOrDefault(p => p.Id == id);

    if (patron == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(MapPatronToDTO(patron));
});

//put patrons, updates patrons address and email properties

app.MapPut("/api/patrons/{id}", (LibraryDbContext db, int id, PatronDTO patronDTO) =>
{
    var patron = db.Patrons.Find(id);

    if (patron == null)
    {
        return Results.NotFound();
    }

    patron.Address = patronDTO.Address;
    patron.Email = patronDTO.Email;

    db.SaveChanges();

    return Results.NoContent();
});

//put patrons, soft deactivates a patron by setting IsActive = false. can be reactivated but while inactive, cannot checkout new materials

app.MapPut("/api/patrons/{id}/deactivate", (LibraryDbContext db, int id) =>
{
    var patron = db.Patrons.Find(id);

    if (patron == null)
    {
        return Results.NotFound();
    }

    patron.IsActive = false;
    db.SaveChanges();

    return Results.NoContent();
});

//put to reactivate patrons, sets IsActive = true

app.MapPut("/api/patrons/{id}/reactivate", (LibraryDbContext db, int id) =>
{
    var patron = db.Patrons.Find(id);

    if (patron == null)
    {
        return Results.NotFound();
    }

    patron.IsActive = true;
    db.SaveChanges();

    return Results.NoContent();
});

//get all checkouts 

app.MapGet("/api/checkouts", (LibraryDbContext db) =>
{
    var checkouts = db.Checkouts
    .Include(co => co.Patron)
    .ToList();

    return Results.Ok(checkouts.Select(MapCheckoutToDTO)
    .ToList());
});

//api/checkouts/overdue, overdue checkouts are materials that havent been returned and are past their due date. overdue if number of days since checkout exce3ed material types checkoutdays and if ReturnDate == null. includes patron + material w calculated late fees

app.MapGet("/api/checkouts/overdue", (LibraryDbContext db) =>
{
    var overdueCheckouts = db.Checkouts
        .Include(co => co.Patron)
        .Include(co => co.Material)
        .ThenInclude(m => m.MaterialType)
        .Where(co => (DateTime.Today - co.CheckoutDate.Value).Days > co.Material.MaterialType.CheckoutDays && co.ReturnDate == null)
        .ToList();

    return Results.Ok(overdueCheckouts.Select(MapCheckoutWithLateFeeToDTO).ToList());
});

//post checkouts, checkout date is set automatically

app.MapPost("/api/checkouts", (LibraryDbContext db, CheckoutDTO checkoutDTO) =>
{
    var checkout = new Checkout
    {
        MaterialId = checkoutDTO.MaterialId,
        PatronId = checkoutDTO.PatronId,
        CheckoutDate = DateTime.Today
    };
     db.Checkouts.Add(checkout);
     db.SaveChanges();

     return Results.Created($"/api/checkouts/{checkout.Id}", checkoutDTO);

});

//put checkouts id return, marks checkout as returned

app.MapPut("/api/checkouts/{id}/return", (LibraryDbContext db, int id) =>
{
    var checkout = db.Checkouts.Find(id);

    if (checkout == null)
    {
        return Results.NotFound();
    }

    checkout.ReturnDate = DateTime.Today;
    db.SaveChanges();

    return Results.NoContent();
});





app.Run();

