using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DemoStation.Core;
using DemoStation.Server.Data;

namespace DemoStation.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly DBContext _context;

        public InvoicesController(DBContext context)
        {
            _context = context;
        }

        // GET: api/Invoices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Invoices>>> GetInvoices()
        {
            return await _context.Invoices.OrderByDescending(i => i.Id).ToListAsync();
        }

        // GET: api/Invoices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Invoices>> GetInvoices(int id)
        {
            var invoices = await _context.Invoices.FindAsync(id);

            if (invoices == null)
            {
                return NotFound();
            }

            return invoices;
        }

        [HttpGet("Last")]
        public async Task<ActionResult<Invoices?>> GetLastInvoice()
        {
            var lastInvoice = await _context.Invoices.OrderByDescending(i => i.Id).FirstOrDefaultAsync();
            if (lastInvoice == null)
            {
                return Ok(null);
            }
            return lastInvoice;
        }
        // PUT: api/Invoices/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInvoice(int id, Invoices invoices)
        {
            if (id != invoices.Id)
            {
                return BadRequest();
            }

            var existingInvoice = await _context.Invoices.FindAsync(id);

            if (existingInvoice == null)
                return NotFound();

            // تحديث الحقول المسموح بها فقط (لا نغير UniqueCode و CreatedAt)
            existingInvoice.CustomerName = invoices.CustomerName;
            existingInvoice.Amount = invoices.Amount;
            existingInvoice.StationId = invoices.StationId;
            existingInvoice.Status = invoices.Status;
            existingInvoice.FuelLiters = invoices.FuelLiters;
            existingInvoice.PriceFuelID = invoices.PriceFuelID;
            

            await _context.SaveChangesAsync();

            return NoContent();

      
        }

        // POST: api/Invoices
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Invoices>> CreateInvoice(Invoices invoices)
        {
            invoices.CreatedAt = DateTime.UtcNow.AddHours(3);
            

            // Generate sequential invoice number per year (starts from 0 each year).
            // Ignore any incoming number_invoice from the client.
            var year = invoices.CreatedAt.Year;
            await using (var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable))
            {
                var lastNumber = await _context.Invoices
                    .Where(i => i.CreatedAt.Year == year)
                    .MaxAsync(i => (int?)i.number_invoice);

                invoices.number_invoice = lastNumber.HasValue ? lastNumber.Value + 1 : 1;

                _context.Invoices.Add(invoices);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            invoices.CreatedAt = DateTime.Now;
            return CreatedAtAction("GetInvoices", new { id = invoices.Id }, invoices);
        }

        // DELETE: api/Invoices/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoices(int id)
        {
            var invoices = await _context.Invoices.FindAsync(id);
            if (invoices == null)
            {
                return NotFound();
            }

            _context.Invoices.Remove(invoices);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<Invoices>>> SearchInvoices([FromQuery] string query)
        {


            var invoices = await _context.Invoices
                .Where(x => x.Id.ToString() == query || x.CustomerName.Contains(query) || x.UniqueCode.Contains(query)
                || x.Status.Contains(query) || x.number_counter.Contains(query) || x.PriceFuelID.ToString() == query
                || x.number_invoice.ToString() == query)
                .ToListAsync();


            return Ok(invoices);
        }
        [HttpGet("ByDate")]
        public async Task<ActionResult<IEnumerable<Invoices>>> GetInvoicesByDate([FromQuery] DateTime? Startdate, [FromQuery] DateTime? EndDate) 
        {
            var query = _context.Invoices.AsQueryable();
            if (!Startdate.HasValue & !EndDate.HasValue)
            {
                var today = DateTime.Today;
                query = query.Where(i => i.CreatedAt.Date == today);
            }
            else {
                if (Startdate.HasValue)
                {
                    query = query.Where(i => i.CreatedAt >= Startdate.Value);
                }
                if (EndDate.HasValue)
                {
                    query = query.Where(i => i.CreatedAt <= EndDate.Value);
                }

               }
            return await query.OrderByDescending(i => i.Id).ToListAsync();
        }

        [HttpGet("Export")]
        public async Task<ActionResult<IEnumerable<Invoices>>> ExportInvoices([FromQuery] DateTime? Startdate, [FromQuery] DateTime? EndDate)
        {
            var query = _context.Invoices.AsQueryable();
            if (Startdate.HasValue)
            {
                query = query.Where(i => i.CreatedAt >= Startdate.Value);
            }
            if (EndDate.HasValue)
            {
                query = query.Where(i => i.CreatedAt <= EndDate.Value);
            }
            var invoices = await query.ToListAsync();
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Id,number_invoice,UniqueCode,Amount,number_counter,amount_fule,PriceFuelID,CustomerName,StationId,Status,FuelLiters,CreatedAt");
            foreach (var invoice in invoices)
            {
                csv.AppendLine($"{invoice.Id},{invoice.number_invoice},{invoice.UniqueCode},{invoice.Amount},{invoice.number_counter},{invoice.amount_fule},{invoice.PriceFuelID},{invoice.CustomerName},{invoice.StationId},{invoice.Status},{invoice.FuelLiters},{invoice.CreatedAt}");
            }
            return File(System.Text.Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "invoices.csv");
        }

        private bool InvoicesExists(int id)
        {
            return _context.Invoices.Any(e => e.Id == id);
        }

     
    }
}
