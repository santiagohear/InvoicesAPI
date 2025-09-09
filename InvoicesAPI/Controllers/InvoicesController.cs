using Invoices.Domain.Entities;
using Invoices.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Invoices.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController(IInvoiceService invoiceService) : ControllerBase
    {
        private readonly IInvoiceService _invoiceService = invoiceService;

        // GET api/<InvoicesController>/5
        [HttpGet]
        public IActionResult Get(int CustomerId, string? InvoiceNumber)
        {
            List<Invoice> invoices = 
                _invoiceService.GetInovicesByFilters(CustomerId, InvoiceNumber);

            return Ok(invoices);
        }

        // POST api/<InvoicesController>
        [HttpPost]
        public IActionResult Post([FromBody] Invoice invoice)
        {
            int createdInvoice = _invoiceService.SaveInvoice(invoice);
            return Ok(createdInvoice);
        }
    }
}
