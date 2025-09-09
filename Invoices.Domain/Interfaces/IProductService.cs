using Invoices.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invoices.Domain.Interfaces
{
    public interface IProductService
    {
        public List<Product> GetAllProducts();
        Product? GetProductoById(int id);
    }
}
