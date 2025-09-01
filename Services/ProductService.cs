using System.Collections.Generic;
using ProductInventoryManager.Web.Models;

namespace ProductInventoryManager.Web.Services
{
    public class ProductService
    {
        private readonly Dictionary<int, Product> _products;

        public ProductService()
        {
            _products = new Dictionary<int, Product>
            {
                { 1, new Product { ProductID = 1, Name = "Laptop", Price = 1200.00m } },
                { 2, new Product { ProductID = 2, Name = "JBL Speaker", Price = 150.00m } },
                { 3, new Product { ProductID = 3, Name = "Tablet", Price = 400.00m } },
                { 4, new Product { ProductID = 4, Name = "Smartphone", Price = 800.00m } },
                { 5, new Product { ProductID = 5, Name = "Monitor", Price = 250.00m } },
                { 6, new Product { ProductID = 6, Name = "Keyboard", Price = 50.00m } },
                { 7, new Product { ProductID = 7, Name = "Mouse", Price = 30.00m } },
                { 8, new Product { ProductID = 8, Name = "Printer", Price = 180.00m } },
                { 9, new Product { ProductID = 9, Name = "Webcam", Price = 70.00m } },
                { 10, new Product { ProductID = 10, Name = "Router", Price = 90.00m } }
            };
        }

        public IEnumerable<Product> GetAll() => _products.Values;

        public Product? GetById(int id) => _products.TryGetValue(id, out var product) ? product : null;

        public void Add(Product product)
        {
            if (!_products.ContainsKey(product.ProductID))
            {
                _products[product.ProductID] = product;
            }
        }

        public void Update(Product product)
        {
            if (_products.ContainsKey(product.ProductID))
            {
                _products[product.ProductID] = product;
            }
        }

        public void Delete(int id)
        {
            if (_products.ContainsKey(id))
            {
                _products.Remove(id);
            }
        }
    }
}
