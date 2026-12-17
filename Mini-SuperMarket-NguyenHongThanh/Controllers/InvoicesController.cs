using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InvoicesController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public InvoicesController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.Employee)
                .AsNoTracking()
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.Employee)
                .Include(i => i.InvoiceDetails!)
                    .ThenInclude(d => d.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.InvoiceId == id);

            if (invoice == null) return NotFound(new { message = $"Không tìm thấy hóa đơn ID = {id}" });
            return Ok(invoice);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Invoice newInvoice)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            newInvoice.InvoiceId = 0;
            if (newInvoice.CreatedAt == default) newInvoice.CreatedAt = DateTime.Now;

            _context.Invoices.Add(newInvoice);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newInvoice.InvoiceId }, newInvoice);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Invoice updateInvoice)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _context.Invoices.FindAsync(id);
            if (existing == null) return NotFound(new { message = $"Không tìm thấy hóa đơn ID = {id}" });

            existing.InvoiceCode = updateInvoice.InvoiceCode;
            existing.TotalAmount = updateInvoice.TotalAmount;
            existing.PaymentMethod = updateInvoice.PaymentMethod;
            existing.CustomerId = updateInvoice.CustomerId;
            existing.EmployeeId = updateInvoice.EmployeeId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound(new { message = $"Không tìm thấy hóa đơn ID = {id}" });

            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Ok(await _context.Invoices.AsNoTracking().ToListAsync());

            var result = await _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.Employee)
                .AsNoTracking()
                .Where(i => i.InvoiceCode.Contains(keyword) || i.PaymentMethod.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }
    }
}