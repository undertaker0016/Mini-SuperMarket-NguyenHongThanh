using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using MySqlConnector;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // 1. DOANH THU THEO THU NGÂN (STORED PROCEDURE: sp_GetRevenueByCashier)
        // GET: api/reports/revenue-by-cashier
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            using (MySqlCommand command = new MySqlCommand("sp_GetRevenueByCashier", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reportList.Add(new CashierRevenueDto
                            {
                                CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m,
                                TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalPointsAwarded"]) : 0
                            });
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure trên MySQL: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // 2. BÀI TẬP 3.1: DOANH THU THEO KHOẢNG NGÀY (sp_GetRevenueByDateRange)
        // GET: api/reports/revenue-by-date?from=2026-01-01&to=2026-12-31
        // =========================================================================
        [HttpGet("revenue-by-date")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var list = new List<object>();
            string connStr = _configuration.GetConnectionString("DefaultConnection")!;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            using (MySqlCommand cmd = new MySqlCommand("sp_GetRevenueByDateRange", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_FromDate", from);
                cmd.Parameters.AddWithValue("p_ToDate", to);

                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                cashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                totalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                totalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m
                            });
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    return StatusCode(500, new { success = false, message = "Lỗi MySQL: " + ex.Message });
                }
            }

            return Ok(new { success = true, from, to, data = list });
        }

        // =========================================================================
        // 3. BÀI TẬP 3.2: TOP 5 SẢN PHẨM BÁN CHẠY (sp_GetTop5SellingProducts)
        // GET: api/reports/top-5-products
        // =========================================================================
        [HttpGet("top-5-products")]
        public IActionResult GetTop5Products()
        {
            var list = new List<object>();
            string connStr = _configuration.GetConnectionString("DefaultConnection")!;

            using (MySqlConnection conn = new MySqlConnection(connStr))
            using (MySqlCommand cmd = new MySqlCommand("sp_GetTop5SellingProducts", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                productId = Convert.ToInt32(reader["ProductId"]),
                                barcode = reader["Barcode"].ToString() ?? string.Empty,
                                productName = reader["ProductName"].ToString() ?? string.Empty,
                                totalQuantitySold = Convert.ToInt32(reader["TotalQuantitySold"]),
                                totalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m
                            });
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    return StatusCode(500, new { success = false, message = "Lỗi MySQL: " + ex.Message });
                }
            }

            return Ok(new { success = true, data = list });
        }
    }
}