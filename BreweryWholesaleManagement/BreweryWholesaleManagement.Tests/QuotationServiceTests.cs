using BreweryWholesaleManagement.API.Database;
using BreweryWholesaleManagement.API.DTOs;
using BreweryWholesaleManagement.API.Entities;
using BreweryWholesaleManagement.API.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;


namespace BreweryWholesaleManagement.Tests
{
    public class QuotationServiceTests : IDisposable
    {
        private readonly BreweryWholesaleDbContext _context;
        private readonly QuotationService _service;

        public QuotationServiceTests()
        {
            var options = new DbContextOptionsBuilder<BreweryWholesaleDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new BreweryWholesaleDbContext(options);
            _context.Database.EnsureDeleted();
            
            _context.Database.EnsureCreated();

            SeedTestData(_context); 

            _service = new QuotationService(_context);
        }

       

        [Fact]
        public async Task EmptyOrder_ThrowsException()
        {
            var request = new QuotationRequestDto(1, new List<OrderItemDto>());

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CalculateQuotationAsync(request));
        }

        [Fact]
        public async Task WholesalerNotFound_ThrowsException()
        {
            var request = new QuotationRequestDto(999, new List<OrderItemDto>
            {
                new(1, 1)
            });

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _service.CalculateQuotationAsync(request));
        }

        [Fact]
        public async Task DuplicateBeers_ThrowsException()
        {
            var request = new QuotationRequestDto(1, new List<OrderItemDto>
            {
                new(1, 2),
                new(1, 3)
            });

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CalculateQuotationAsync(request));
        }

        [Fact]
        public async Task QuantityExceedsStock_ThrowsException()
        {
            var request = new QuotationRequestDto(1, new List<OrderItemDto>
            {
                new(1, 500) 
            });

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CalculateQuotationAsync(request));
        }

        

        [Fact]
        public async Task ValidOrder_NoDiscount()
        {
            var request = new QuotationRequestDto(1, new List<OrderItemDto>
            {
                new(1, 5)
            });

            var result = await _service.CalculateQuotationAsync(request);

            result.TotalPrice.Should().Be(11.00m);
            result.Discount.Should().Be(0m);
            result.FinalPrice.Should().Be(11.00m);
        }

        [Fact]
        public async Task ValidOrder_10PercentDiscount()
        {
            var request = new QuotationRequestDto(1, new List<OrderItemDto>
            {
                new(1, 11)
            });

            var result = await _service.CalculateQuotationAsync(request);

            result.TotalPrice.Should().Be(24.20m);
            result.Discount.Should().Be(2.42m);
            result.FinalPrice.Should().Be(21.78m);
        }

        [Fact]
        public async Task ValidOrder_20PercentDiscount()
        {
            var request = new QuotationRequestDto(1, new List<OrderItemDto>
            {
                new(1, 15),
                new(2, 10)
            });

            var result = await _service.CalculateQuotationAsync(request);

            result.TotalPrice.Should().Be(56.00m);
            result.Discount.Should().Be(11.20m);
            result.FinalPrice.Should().Be(44.80m);
        }

        //SEED

        private static void SeedTestData(BreweryWholesaleDbContext context)
        {
            var brewery = new Brewery
            {
                Id = 1,
                BreweryName =  "Abbaye de Leffe"
            };

            var beer1 = new Beer
            {
                Id = 1,
                BeerName = "Leffe Blonde",
                AlcoholContent = 6.6m,
                Price = 2.20m,
                Brewery = brewery
            };

            var beer2 = new Beer
            {
                Id = 2,
                BeerName = "Leffe Brune",
                AlcoholContent = 6.5m,
                Price = 2.30m,
                Brewery = brewery
            };

            var wholesaler = new Wholesaler
            {
                Id = 1,
                WholesalerName = "GeneDrinks"
            };

            context.AddRange(brewery, beer1, beer2, wholesaler);

            context.WholesalerBeers.AddRange(
                new WholesalerBeer
                {
                    WholesalerId = 1,
                    BeerId = 1,
                    Beer = beer1,
                    Stock = 100 
                },
                new WholesalerBeer
                {
                    WholesalerId = 1,
                    BeerId = 2,
                    Beer = beer2,
                    Stock = 100 
                }
            );

            context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
