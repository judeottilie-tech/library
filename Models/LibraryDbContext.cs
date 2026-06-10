using Microsoft.EntityFrameworkCore;
using Library.Models;

public class LibraryDbContext : DbContext
{
    public DbSet<Material> Materials { get; set; }
    public DbSet<MaterialType> MaterialTypes { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Patron> Patrons { get; set; }
    public DbSet<Checkout> Checkouts { get; set; }

    public LibraryDbContext(DbContextOptions<LibraryDbContext> context) : base(context)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MaterialType>().HasData(new MaterialType[]
        {
            new MaterialType
            {
                Id = 1,
                Name = "Book",
                CheckoutDays = 14
            },
            new MaterialType
            {
                Id = 2,
                Name = "Periodical",
                CheckoutDays = 14,
            },
            new MaterialType
            {
                Id = 3,
                Name = "CD",
                CheckoutDays = 7,
            },
        });

        modelBuilder.Entity<Genre>().HasData(new Genre[]
        {
            new Genre 
            { 
                Id = 1, 
                Name = "Science Fiction" 
            },
            new Genre 
            { 
                Id = 2, 
                Name = "History" 
            },
            new Genre 
            { 
                Id = 3, 
                Name = "Mystery" 
            },
            new Genre 
            { 
                Id = 4, 
                Name = "Biography" 
            },
            new Genre 
            { 
                Id = 5, 
                Name = "Fantasy" 
            },
        });

        modelBuilder.Entity<Patron>().HasData(new Patron[]
        {
            new Patron
            {
                Id = 1,
                FirstName = "Garfield",
                LastName = "Lasagna",
                Address = "3377 Odie Ln",
                Email = "garfield@thecat.com",
                IsActive = true
            },
            new Patron
            {
                Id = 2,
                FirstName = "Nermal",
                LastName = "Thecat",
                Address = "783 Clown Rd",
                Email = "nermal@thecat.com",
                IsActive = true
            },
            new Patron
            {
                Id = 3,
                FirstName = "Tim",
                LastName = "Lyle",
                Address = "67 Old Ct",
                Email = "timothy@school.org",
                IsActive = false
            },
        });

        modelBuilder.Entity<Material>().HasData(new Material[]
        {
            new Material 
            { 
                Id = 1,  
                MaterialName = "Dune",                              
                MaterialTypeId = 1, 
                GenreId = 1 
            },
            new Material 
            { 
                Id = 2,  
                MaterialName = "Sapiens",                           
                MaterialTypeId = 1, 
                GenreId = 2 
            },
            new Material 
            { 
                Id = 3,  
                MaterialName = "The Name of the Wind",              
                MaterialTypeId = 1, 
                GenreId = 5 
            },
            new Material 
            { 
                Id = 4,  
                MaterialName = "The Girl with the Dragon Tattoo",   
                MaterialTypeId = 1, 
                GenreId = 3 
            },
            new Material 
            { 
                Id = 5,  
                MaterialName = "Steve Jobs",                        
                MaterialTypeId = 1, 
                GenreId = 4 
            },
            new Material 
            { 
                Id = 6,  
                MaterialName = "National Geographic Jan 2024",      
                MaterialTypeId = 2, 
                GenreId = 2 
            },
            new Material 
            { 
                Id = 7,  
                MaterialName = "Scientific American Feb 2024",      
                MaterialTypeId = 2, 
                GenreId = 1 
            },
            new Material 
            { 
                Id = 8,  
                MaterialName = "Dark Side of the Moon",             
                MaterialTypeId = 3, 
                GenreId = 1 
            },
            new Material 
            { 
                Id = 9,  
                MaterialName = "Kind of Blue",                      
                MaterialTypeId = 3, 
                GenreId = 2 
            },
            new Material 
            { 
                Id = 10, 
                MaterialName = "Foundation",                        
                MaterialTypeId = 1, 
                GenreId = 1 
            },

        });
    }

}