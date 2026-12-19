using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mini_SuperMarket_NguyenHongThanh.Models;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng trống!" });

            Customer? customer = null;
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.PhoneNumber == request.CustomerPhone.Trim());
            }

            decimal total = 0;
            var details = new List<OrderDetail>();

            foreach (var item in request.Items)
            {
                var prod = await _context.Products.FindAsync(item.ProductId);
                if (prod == null)
                    return BadRequest(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}" });

                if (prod.StockQuantity < item.Quantity)
                    return BadRequest(new { message = $"'{prod.ProductName}' chỉ còn tồn {prod.StockQuantity}!" });

                prod.StockQuantity -= item.Quantity;
                decimal lineTotal = prod.Price * item.Quantity;
                total += lineTotal;

                details.Add(new OrderDetail
                {
                    ProductId = prod.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = prod.Price,
                    TotalPrice = lineTotal
                });
            }

            var order = new Order
            {
                OrderCode = $"ORD-{DateTime.Now:yyyyMMddHHmmss}",
                CreatedAt = DateTime.Now,
                CashierUsername = request.CashierUsername,
                CustomerId = customer?.CustomerId,
                TotalAmount = total,
                OrderDetails = details
            };

            if (customer != null)
            {
                customer.RewardPoints += (int)(total / 10000);
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, order.OrderCode, order.TotalAmount });
        }

        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuickReport([FromQuery] DateTime? date)
        {
            var targetDate = (date ?? DateTime.Today).Date;
            var nextDate = targetDate.AddDays(1);

            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.CreatedAt >= targetDate && o.CreatedAt < nextDate)
                .ToListAsync();

            var orderIds = orders.Select(o => o.OrderId).ToList();

            var bestSeller = await _context.OrderDetails
                .Include(d => d.Product)
                .AsNoTracking()
                .Where(d => orderIds.Contains(d.OrderId))
                .GroupBy(d => d.Product != null ? d.Product.ProductName : "Không rõ")
                .Select(g => new { Name = g.Key, Qty = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Qty)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                totalOrders = orders.Count,
                totalRevenue = orders.Sum(o => o.TotalAmount),
                bestSeller = bestSeller != null ? $"{bestSeller.Name} ({bestSeller.Qty})" : "Chưa có"
            });
        }
    }

    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}