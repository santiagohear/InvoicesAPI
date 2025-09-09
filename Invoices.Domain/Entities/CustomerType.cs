using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invoices.Domain.Entities
{
    public class CustomerType
    {
        public int Id { get; set; }
        public string TipoCliente { get; set; } = null!;
    }
}
