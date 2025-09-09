using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invoices.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string RazonSocial { get; set; } = null!;
        public int IdTipoCliente { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string RFC { get; set; } = null!;
        public CustomerType? TipoCliente { get; set; }
    }
}
