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
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Products.Include(p => p.Category).AsNoTracking().ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var prod = await _context.Products.Include(p => p.Category).AsNoTracking().FirstOrDefaultAsync(p => p.ProductId == id);
            return prod == null ? NotFound() : Ok(prod);
        }

        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var prod = await _context.Products.Include(p => p.Category).AsNoTracking().FirstOrDefaultAsync(p => p.Barcode == barcode);
            return prod == null ? NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" }) : Ok(prod);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return await GetAll();
            return Ok(await _context.Products.Include(p => p.Category).AsNoTracking()
                .Where(p => p.ProductName.Contains(keyword) || p.Barcode.Contains(keyword))
                .ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Product p)
        {
            p.ProductId = 0;
            _context.Products.Add(p);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = p.ProductId }, p);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product p)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return NotFound();
            existing.Barcode = p.Barcode;
            existing.ProductName = p.ProductName;
            existing.Price = p.Price;
            existing.StockQuantity = p.StockQuantity;
            existing.CategoryId = p.CategoryId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return NotFound();
            _context.Products.Remove(existing);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}