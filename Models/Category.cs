namespace CoffeeShopAPI.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Coffee> Coffees { get; set; } = new List<Coffee>();
    }
}
