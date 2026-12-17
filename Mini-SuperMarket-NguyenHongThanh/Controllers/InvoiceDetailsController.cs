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
    public class InvoiceDetailsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public InvoiceDetailsController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.InvoiceDetails
                .Include(d => d.Product)
                .AsNoTracking()
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("by-invoice/{invoiceId}")]
        public async Task<IActionResult> GetByInvoiceId(int invoiceId)
        {
            var details = await _context.InvoiceDetails
                .Include(d => d.Product)
                .AsNoTracking()
                .Where(d => d.InvoiceId == invoiceId)
                .ToListAsync();

            return Ok(details);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InvoiceDetail detail)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            detail.InvoiceDetailId = 0;
            detail.SubTotal = detail.Quantity * detail.UnitPrice;

            _context.InvoiceDetails.Add(detail);
            await _context.SaveChangesAsync();
            return Ok(detail);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] InvoiceDetail updateDetail)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _context.InvoiceDetails.FindAsync(id);
            if (existing == null) return NotFound(new { message = $"Không tìm thấy chi tiết hóa đơn ID = {id}" });

            existing.InvoiceId = updateDetail.InvoiceId;
            existing.ProductId = updateDetail.ProductId;
            existing.Quantity = updateDetail.Quantity;
            existing.UnitPrice = updateDetail.UnitPrice;
            existing.SubTotal = updateDetail.Quantity * updateDetail.UnitPrice;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var detail = await _context.InvoiceDetails.FindAsync(id);
            if (detail == null) return NotFound(new { message = $"Không tìm thấy chi tiết hóa đơn ID = {id}" });

            _context.InvoiceDetails.Remove(detail);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}