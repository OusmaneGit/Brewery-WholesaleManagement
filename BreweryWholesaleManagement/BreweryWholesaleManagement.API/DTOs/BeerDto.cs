namespace BreweryWholesaleManagement.API.DTOs
{
    public record BeerDto(
        int Id,
        string Name,
        decimal AlcoholContent,
        decimal Price,
        string BreweryName,
        List<WholesalerStockDto> Wholesalers
    );

    public record WholesalerStockDto(int WholesalerId, string WholesalerName, int Stock);
    public record CreateBeerDto(string BeerName, decimal AlcoholContent, decimal Price, int BreweryId);
    public record AddBeerToWholesalerDto(int BeerId, int Stock);
    public record UpdateStockDto(int Quantity);
}
