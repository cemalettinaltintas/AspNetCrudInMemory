namespace AspNetCrudInMemory.Models
{
    public class ProductRepository
    {
        private static List<Product> _products = new List<Product>();
        private static List<Category> _categories = new List<Category> {
            new Category{Id=1,Name="Elektronik"},
            new Category{Id=2,Name="Kırtasiye"},
            new Category{Id=3,Name="Beyaz Eşya"},
            new Category{Id=4,Name="Küçük Ev Aletleri"}
        };
        public List<Product> GetAll() => _products;
        public List<Category> GetCategories() => _categories;// Kategori listesini verir.

        public void Add(Product product)
        {
            product.Id=_products.Any() ? _products.Max(p=>p.Id)+1 : 1;
            
            //Kategori nesnesini ID'ye göre eşleştirelim (listelemede görünmesi için)
            product.Category = _categories.Find(c => c.Id == product.CategoryId);
            _products.Add(product);
        }
        public Product GetById(int id) => _products.FirstOrDefault(p=>p.Id==id);
        public void Delete(int id) =>_products.RemoveAll(p=>p.Id==id);
        public void Update(Product updatedProduct)
        {
            var existingProduct=GetById(updatedProduct.Id);
            if (existingProduct != null)
            {
                existingProduct.Name=updatedProduct.Name;
                existingProduct.Price=updatedProduct.Price;
                existingProduct.Stock=updatedProduct.Stock;
                existingProduct.CategoryId=updatedProduct.CategoryId;

                existingProduct.Category = GetCategories().Find(c => c.Id == updatedProduct.CategoryId);
            }
        }
    }
}