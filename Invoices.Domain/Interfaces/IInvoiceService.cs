using Invoices.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invoices.Domain.Interfaces
{
    public interface IInvoiceService
    {
        List<Invoice> GetInovicesByFilters(int? clienteId = null, string? numero = null);
        int SaveInvoice(Invoice invoice);
    }
}
