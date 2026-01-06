using BreweryWholesaleManagement.API.Database;
using BreweryWholesaleManagement.API.DTOs;
using BreweryWholesaleManagement.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace BreweryWholesaleManagement.API.Services
{
    public class BeerService(BreweryWholesaleDbContext context)
    {
        public async Task<List<BeerDto>> GetAllBeersAsync()
        {
            var beers = await context.Beers
                .Include(b => b.Brewery)
                .Include(b => b.WholesalerBeers)
                .ThenInclude(wb => wb.Wholesaler)
                .ToListAsync();

            return beers.Select(b => new BeerDto(
                b.Id,
                b.BeerName,
                b.AlcoholContent,
                b.Price,
                b.Brewery?.BreweryName ?? "",
                b.WholesalerBeers.Select(wb => new WholesalerStockDto(
                    wb.WholesalerId,
                    wb.Wholesaler?.WholesalerName ?? "",
                    wb.Stock
                )).ToList()
            )).ToList();
        }

        public async Task<BeerDto> CreateBeerAsync(CreateBeerDto dto)
        {
            var beer = new Beer
            {
                BeerName = dto.BeerName,
                AlcoholContent = dto.AlcoholContent,
                Price = dto.Price,
                BreweryId = dto.BreweryId
            };

            context.Beers.Add(beer);
            await context.SaveChangesAsync();

            var created = await context.Beers
                .Include(b => b.Brewery)
                .FirstAsync(b => b.Id == beer.Id);

            return new BeerDto(
                created.Id,
                created.BeerName,
                created.AlcoholContent,
                created.Price,
                created.Brewery?.BreweryName ?? "",
                new List<WholesalerStockDto>()
            );
        }

        public async Task DeleteBeerAsync(int id)
        {
            var beer = await context.Beers.FindAsync(id);
            if (beer == null)
                throw new KeyNotFoundException($"Beer {id} not found");

            context.Beers.Remove(beer);
            await context.SaveChangesAsync();
        }
    }
}
