using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invoices.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string NombreProducto { get; set; } = "";
        public string ImagenProducto { get; set; } = "";
        public decimal PrecioUnitario { get; set; }
        public int ext { get; set; }
    }
}
