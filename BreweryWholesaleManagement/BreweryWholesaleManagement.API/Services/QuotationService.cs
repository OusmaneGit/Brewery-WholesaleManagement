using BreweryWholesaleManagement.API.Database;
using BreweryWholesaleManagement.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BreweryWholesaleManagement.API.Services
{
    public class QuotationService(BreweryWholesaleDbContext context)
    {
        public async Task<QuotationResponseDto> CalculateQuotationAsync(QuotationRequestDto request)
        {
            // Une commande ne peut être vide
            if (request.Items == null || !request.Items.Any())
                throw new ArgumentException("Order cannot be empty");

            // Un grossiste doit exister
            var wholesaler = await context.Wholesalers
                .Include(w => w.WholesalerBeers)
                    .ThenInclude(wb => wb.Beer)
                .FirstOrDefaultAsync(w => w.Id == request.WholesalerId);

            if (wholesaler == null)
                throw new KeyNotFoundException($"Wholesaler {request.WholesalerId} not found");

            // Pas de bières en double
            var beerIds = request.Items.Select(i => i.BeerId).ToList();
            if (beerIds.Count != beerIds.Distinct().Count())
                throw new ArgumentException("Order contains duplicate beers");

            var items = new List<QuotationItemDto>();
            decimal totalPrice = 0;

            foreach (var item in request.Items)
            {
                // Rule: Beer doit etre vendu par le grossiste 
                var beerWholesaler = wholesaler.WholesalerBeers.FirstOrDefault(x => x.BeerId == item.BeerId);
                if (beerWholesaler == null)
                    throw new ArgumentException($"Beer {item.BeerId} not sold by this wholesaler");

                //  Quantité ne doit pas exceeder  le stock
                if (item.Quantity > beerWholesaler.Stock)
                    throw new ArgumentException($"Quantity ({item.Quantity}) exceeds stock ({beerWholesaler.Stock}) for beer {item.BeerId}");

                var itemTotal = beerWholesaler.Beer!.Price * item.Quantity;
                totalPrice += itemTotal;

                items.Add(new QuotationItemDto(
                    beerWholesaler.Beer.BeerName,
                    item.Quantity,
                    beerWholesaler.Beer.Price,
                    itemTotal
                ));
            }

            // Calcul reduction: 10% > 10 boissons, 20% > 20 boissons
            var totalQuantity = request.Items.Sum(i => i.Quantity);
            //decimal discountPercent = totalQuantity > 20 ? 0.20m : totalQuantity > 10 ? 0.10m : 0m;
            decimal discountPercent = totalQuantity switch
            {
                >= 20 => 0.20m,
                >= 10 => 0.10m,
                _ => 0m
            };



            var discount = totalPrice * discountPercent;
            var finalPrice = totalPrice - discount;

            var orderSummary = $"Order for {totalQuantity} items. Subtotal: €{totalPrice:F2}. " +
                         (discountPercent > 0 ? $"Discount ({discountPercent * 100}%): €{discount:F2}. " : "") +
                         $"Total: €{finalPrice:F2}";

            return new QuotationResponseDto(totalPrice, discount, finalPrice, items, orderSummary);
        }
    }
}
