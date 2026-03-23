namespace AspNetCrudInMemory.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        //İlişki tanımı
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
