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
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product p)
        {
            if (p.Price <= 0 || p.StockQuantity < 0 || string.IsNullOrWhiteSpace(p.Barcode) || string.IsNullOrWhiteSpace(p.ProductName))
                return BadRequest(new { message = "Mã vạch, tên sản phẩm hợp lệ; đơn giá phải > 0 và tồn kho >= 0!" });
            string barcode = p.Barcode.Trim();
            if (await _context.Products.AnyAsync(x => x.Barcode == barcode))
                return Conflict(new { message = $"Mã vạch '{barcode}' đã tồn tại!" });
            p.ProductId = 0;
            p.Barcode = barcode;
            p.ProductName = p.ProductName.Trim();
            _context.Products.Add(p);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = p.ProductId }, p);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product p)
        {
            if (p.Price <= 0 || p.StockQuantity < 0 || string.IsNullOrWhiteSpace(p.Barcode) || string.IsNullOrWhiteSpace(p.ProductName))
                return BadRequest(new { message = "Mã vạch, tên sản phẩm hợp lệ; đơn giá phải > 0 và tồn kho >= 0!" });
            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return NotFound();
            string barcode = p.Barcode.Trim();
            if (await _context.Products.AnyAsync(x => x.Barcode == barcode && x.ProductId != id))
                return Conflict(new { message = $"Mã vạch '{barcode}' đã thuộc sản phẩm khác!" });
            existing.Barcode = barcode;
            existing.ProductName = p.ProductName.Trim();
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
