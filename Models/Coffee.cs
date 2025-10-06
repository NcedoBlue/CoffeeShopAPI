namespace CoffeeShopAPI.Models
{
    public class Coffee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Size { get; set; } // Small, Medium, Large
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public Category Category{ get; set; }
        }
}
