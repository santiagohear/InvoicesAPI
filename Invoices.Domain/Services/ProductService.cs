using Inovices.Infrastructure.Interfaces;
using Invoices.Domain.Constants;
using Invoices.Domain.Entities;
using Invoices.Domain.Interfaces;

namespace Invoices.Domain.Services
{
    public class ProductService(IStoredProcedureHelper spExecutor) : IProductService
    {
        private readonly IStoredProcedureHelper _spExecutor = spExecutor;

        public List<Product> GetAllProducts()
        {
            return _spExecutor.ExecuteReader(Dictionary.GetProducts, reader => new Product
            {
                Id = Convert.ToInt32(reader["Id"]),
                NombreProduto = reader["NombreProduto"].ToString()!,
                PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                ext = Convert.ToInt32(reader["ext"])
            });
        }

        public Product? GetProductoById(int id)
        {
            var parameters = new Dictionary<string, object> { { "@IdProducto", id } };

            return _spExecutor.ExecuteReader(Dictionary.GetProductById, reader => new Product
            {
                Id = Convert.ToInt32(reader["Id"]),
                NombreProduto = reader["NombreProduto"].ToString()!,
                PrecioUnitario = Convert.ToDecimal(reader["Precio"]),
                ext = Convert.ToInt32(reader["Stock"])
            }, parameters).FirstOrDefault();
        }
    }
}
