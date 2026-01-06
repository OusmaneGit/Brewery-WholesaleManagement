namespace BreweryWholesaleManagement.API.Entities
{
    public class Brewery
    {
        public int Id { get; set; }
        public string BreweryName { get; set; } = string.Empty;
        public ICollection<Beer> Beers { get; set; } = new List<Beer>();
    }
}
