using BreweryWholesaleManagement.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace BreweryWholesaleManagement.API.Database
{
    public class BreweryWholesaleDbContext(DbContextOptions<BreweryWholesaleDbContext> options) : DbContext(options)
    {
        public DbSet<Brewery> Breweries { get; set; }
        public DbSet<Beer> Beers { get; set; }
        public DbSet<Wholesaler> Wholesalers { get; set; }
        public DbSet<WholesalerBeer> WholesalerBeers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WholesalerBeer>()
                .HasKey(wb => new { wb.WholesalerId, wb.BeerId });

            //comment when run unittests 
            //// Seed data
            //modelBuilder.Entity<Brewery>().HasData(
            //    new Brewery { Id = 1, BreweryName = "Abbaye de Leffe" }
                
            //);

            //modelBuilder.Entity<Beer>().HasData(
            //    new Beer { Id = 1, BeerName = "Leffe Blonde", AlcoholContent = 6.6m, Price = 2.20m, BreweryId = 1 }
              
            //);

            //modelBuilder.Entity<Wholesaler>().HasData(
            //    new Wholesaler { Id = 1, WholesalerName = "GeneDrinks" }
            //    //new Wholesaler { Id = 2, WholesalerName = "BeerWorld" }
            //);

            ////modelBuilder.Entity<WholesalerBeer>().HasData(
            ////    new WholesalerBeer { WholesalerId = 1, BeerId = 1, Stock = 10 },
            ////    new WholesalerBeer { WholesalerId = 1, BeerId = 2, Stock = 15 },
            ////    new WholesalerBeer { WholesalerId = 2, BeerId = 1, Stock = 25 },
            ////    new WholesalerBeer { WholesalerId = 2, BeerId = 3, Stock = 8 }
            ////);
        }
    }
}
