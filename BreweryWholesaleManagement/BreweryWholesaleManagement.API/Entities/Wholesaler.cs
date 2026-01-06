namespace BreweryWholesaleManagement.API.Entities
{
    public class Wholesaler
    {
        public int Id { get; set; }
        public string WholesalerName { get; set; } = string.Empty;
        public ICollection<WholesalerBeer> WholesalerBeers { get; set; } = new List<WholesalerBeer>();
    }
}
