using Invoices.Domain.Entities;

namespace Invoices.Domain.Interfaces
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
        Product? GetProductById(int id);
    }
}
