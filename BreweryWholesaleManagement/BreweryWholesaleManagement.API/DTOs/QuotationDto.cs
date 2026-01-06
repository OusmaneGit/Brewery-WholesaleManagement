namespace BreweryWholesaleManagement.API.DTOs
{
    public record QuotationRequestDto(int WholesalerId, List<OrderItemDto> Items);
    public record OrderItemDto(int BeerId, int Quantity);

    public record QuotationResponseDto(
        decimal TotalPrice,
        decimal Discount,
        decimal FinalPrice,
        List<QuotationItemDto> Items,
        string Summary
    );

    public record QuotationItemDto(string BeerName, int Quantity, decimal UnitPrice, decimal TotalPrice);
}
