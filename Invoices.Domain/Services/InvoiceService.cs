using Inovices.Infrastructure.Interfaces;
using Invoices.Domain.Constants;
using Invoices.Domain.Entities;
using Invoices.Domain.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Invoices.Domain.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IStoredProcedureHelper _spExecutor;
        public InvoiceService(IStoredProcedureHelper spExecutor)
        {
            _spExecutor = spExecutor;
        }

        public List<Invoice> GetInovicesByFilters(int? clienteId = null, string? numero = null)
        {
            var parameters = new Dictionary<string, object>();
            if (clienteId.HasValue) parameters.Add("@IdCliente", clienteId.Value);
            if (!string.IsNullOrEmpty(numero)) parameters.Add("@NumeroFactura", numero);

            return _spExecutor.ExecuteReader(Dictionary.GetInvoices, reader => new Invoice
            {
                Id = Convert.ToInt32(reader["IdFactura"]),
                FechaEmisionFactura = Convert.ToDateTime(reader["Fecha"]),
                IdCliente = Convert.ToInt32(reader["IdCliente"]),
                NumeroFactura = Convert.ToInt32(reader["NumeroFactura"]),
                NumeroTotalArticulos = Convert.ToInt32(reader["NumeroTotalArticulos"]),
                SubTotalFacturas = Convert.ToDecimal(reader["SubTotalFacturas"]),
                TotalImpuestos = Convert.ToDecimal(reader["TotalImpuestos"]),
                TotalFactura = Convert.ToDecimal(reader["TotalFactura"]),
                Customer = new Customer
                {
                    Id = Convert.ToInt32(reader["IdCliente"]),
                    RazonSocial = reader["Cliente"].ToString()!
                }
            }, parameters);
        }

        public int SaveInvoice(Invoice invoice)
        {
            var parameters = new List<SqlParameter>
            {
                new("@FechaEmisionFactura", invoice.FechaEmisionFactura),
                new("@IdCliente", invoice.IdCliente),
                new("@NumeroFactura", invoice.NumeroFactura),
                new("@NumeroTotalArticulos", invoice.NumeroTotalArticulos),
                new("@SubTotalFacturas", invoice.SubTotalFacturas),
                new("@TotalImpuestos", invoice.TotalImpuestos),
                new("@TotalFactura", invoice.TotalFactura)
            };

            var dtDetalles = new DataTable();
            dtDetalles.Columns.Add("IdProducto", typeof(int));
            dtDetalles.Columns.Add("CantidadDeProducto", typeof(int));
            dtDetalles.Columns.Add("PrecioUnitarioProducto", typeof(decimal));
            dtDetalles.Columns.Add("SubTotalProducto", typeof(decimal));
            dtDetalles.Columns.Add("Notas", typeof(string));

            foreach (var d in invoice.Details ?? new List<InvoiceDetail>())
            {
                dtDetalles.Rows.Add(
                    d.IdProducto,
                    d.CantidadDeProducto,
                    d.PrecioUnitarioProducto,
                    d.SubTotalProducto,
                    d.Notas
                );
            }

            var tvpParam = new SqlParameter("@Detalles", dtDetalles)
            {
                SqlDbType = SqlDbType.Structured,
                TypeName = "dbo.InvoiceDetailType"
            };

            parameters.Add(tvpParam);

            var result = _spExecutor.ExecuteReader("SaveFactura", reader =>
                Convert.ToInt32(reader["IdFactura"]), parameters.ToDictionary(p => p.ParameterName, p => p.Value));

            return result.FirstOrDefault();
        }
    }
}
