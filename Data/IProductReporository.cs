using WebApplication1.Models;

namespace WebApplication1.Data;

public interface IProductReporository
{
    public Product AddProduct(Product product);
    public IEnumerable<Product> GetProducts();
}
