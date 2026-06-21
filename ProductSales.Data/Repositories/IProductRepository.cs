using ProductSales.Data.Model;

namespace ProductSales.Data.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product Get(int id);
        Product Create(Product product);
        void Update(Product product);
        void Delete(int id);
        IEnumerable<Product> GetBySellerId(int sellerId); 
    }
}