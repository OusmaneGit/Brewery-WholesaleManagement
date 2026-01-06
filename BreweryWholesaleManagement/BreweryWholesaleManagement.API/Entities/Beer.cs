namespace BreweryWholesaleManagement.API.Entities
{
    public class Beer
    {
        public int Id { get; set; }
        public string BeerName { get; set; } = string.Empty;
        public decimal AlcoholContent { get; set; }
        public decimal Price { get; set; }
        public int BreweryId { get; set; }
        public Brewery? Brewery { get; set; }
        public ICollection<WholesalerBeer> WholesalerBeers { get; set; } = new List<WholesalerBeer>();
    }
}
