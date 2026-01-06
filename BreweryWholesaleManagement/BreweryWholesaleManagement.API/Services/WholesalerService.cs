using BreweryWholesaleManagement.API.Database;
using BreweryWholesaleManagement.API.DTOs;
using BreweryWholesaleManagement.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace BreweryWholesaleManagement.API.Services
{
    public class WholesalerService(BreweryWholesaleDbContext context)
    {
        public async Task AddBeerToWholesalerAsync(int wholesalerId, AddBeerToWholesalerDto dto)
        {
            var wholesaler = await context.Wholesalers.FindAsync(wholesalerId);
            if (wholesaler == null)
                throw new KeyNotFoundException($"Wholesaler {wholesalerId} not found");

            var beer = await context.Beers.FindAsync(dto.BeerId);
            if (beer == null)
                throw new KeyNotFoundException($"Beer {dto.BeerId} not found");

            var exists = await context.WholesalerBeers
                .AnyAsync(wb => wb.WholesalerId == wholesalerId && wb.BeerId == dto.BeerId);

            if (exists)
                throw new InvalidOperationException("Beer already exists for this wholesaler");

            context.WholesalerBeers.Add(new WholesalerBeer
            {
                WholesalerId = wholesalerId,
                BeerId = dto.BeerId,
                Stock = dto.Stock
            });

            await context.SaveChangesAsync();
        }

        public async Task UpdateStockAsync(int wholesalerId, int beerId, int quantity)
        {
            var wholesalerBeers = await context.WholesalerBeers
                .FirstOrDefaultAsync(x => x.WholesalerId == wholesalerId && x.BeerId == beerId);

            if (wholesalerBeers == null)
                throw new KeyNotFoundException($"Beer {beerId} not found for wholesaler {wholesalerId}");

            wholesalerBeers.Stock = quantity;
            await context.SaveChangesAsync();
        }
    }
}
