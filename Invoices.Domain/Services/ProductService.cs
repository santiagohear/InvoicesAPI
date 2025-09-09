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
                NombreProducto = reader["NombreProducto"].ToString()!,
                ImagenProducto = reader["ImagenProducto"] as byte[] != null ? Convert.ToBase64String(reader["ImagenProducto"] as byte[]) : string.Empty,
                PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                ext = Convert.ToInt32(reader["ext"])
            });
        }

        public Product? GetProductById(int id)
        {
            var parameters = new Dictionary<string, object> { { "@IdProducto", id } };

            return _spExecutor.ExecuteReader(Dictionary.GetProductById, reader => new Product
            {
                Id = Convert.ToInt32(reader["Id"]),
                NombreProducto = reader["NombreProducto"].ToString()!,
                ImagenProducto = reader["ImagenProducto"] as byte[] != null ? Convert.ToBase64String(reader["ImagenProducto"] as byte[]) : string.Empty,
                PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                ext = Convert.ToInt32(reader["ext"])
            }, parameters).FirstOrDefault();
        }
    }
}
