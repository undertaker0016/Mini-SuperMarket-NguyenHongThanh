using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mini_SuperMarket_NguyenHongThanh.Models;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Select(u => new { u.Id, u.Username, u.FullName, u.Role, u.IsActive })
                .ToListAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] User newUser)
        {
            if (await _context.Users.AnyAsync(u => u.Username == newUser.Username))
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });

            newUser.Id = 0;
            newUser.IsActive = true;
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { newUser.Id, newUser.Username, newUser.FullName, newUser.Role, newUser.IsActive });
        }

        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            user.Password = "123456";
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã đặt lại mật khẩu về 123456." });
        }

        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new { user.Id, user.IsActive });
        }
    }
}