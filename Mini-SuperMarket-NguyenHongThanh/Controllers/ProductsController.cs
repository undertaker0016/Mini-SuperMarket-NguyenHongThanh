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
        {
            var list = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound(new { message = $"Không tìm thấy sản phẩm ID = {id}" });
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (await _context.Products.AnyAsync(p => p.Barcode == newProduct.Barcode))
                return BadRequest(new { message = "Mã vạch sản phẩm đã tồn tại!" });

            newProduct.ProductId = 0;
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return NotFound(new { message = $"Không tìm thấy sản phẩm ID = {id}" });

            existing.Barcode = updateProduct.Barcode;
            existing.ProductName = updateProduct.ProductName;
            existing.Unit = updateProduct.Unit;
            existing.Origin = updateProduct.Origin;
            existing.Price = updateProduct.Price;
            existing.StockQuantity = updateProduct.StockQuantity;
            existing.CategoryId = updateProduct.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = $"Không tìm thấy sản phẩm ID = {id}" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Ok(await _context.Products.Include(p => p.Category).AsNoTracking().ToListAsync());

            var result = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.ProductName.Contains(keyword) || p.Barcode.Contains(keyword) || (p.Origin != null && p.Origin.Contains(keyword)))
                .ToListAsync();

            return Ok(result);
        }
    }
}