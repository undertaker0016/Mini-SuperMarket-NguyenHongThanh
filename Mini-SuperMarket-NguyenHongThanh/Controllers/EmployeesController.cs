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
    public class EmployeesController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public EmployeesController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Employees.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmployeeId == id);
            if (emp == null) return NotFound(new { message = $"Không tìm thấy nhân viên ID = {id}" });
            return Ok(emp);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Employee newEmp)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (await _context.Employees.AnyAsync(e => e.Username == newEmp.Username))
                return BadRequest(new { message = "Tên đăng nhập đã tồn tại!" });

            newEmp.EmployeeId = 0;
            _context.Employees.Add(newEmp);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newEmp.EmployeeId }, newEmp);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee updateEmp)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _context.Employees.FindAsync(id);
            if (existing == null) return NotFound(new { message = $"Không tìm thấy nhân viên ID = {id}" });

            existing.FullName = updateEmp.FullName;
            existing.Username = updateEmp.Username;
            existing.Role = updateEmp.Role;
            existing.PhoneNumber = updateEmp.PhoneNumber;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp == null) return NotFound(new { message = $"Không tìm thấy nhân viên ID = {id}" });

            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Ok(await _context.Employees.AsNoTracking().ToListAsync());

            var result = await _context.Employees
                .AsNoTracking()
                .Where(e => e.FullName.Contains(keyword) || e.Username.Contains(keyword) || e.Role.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }
    }
}