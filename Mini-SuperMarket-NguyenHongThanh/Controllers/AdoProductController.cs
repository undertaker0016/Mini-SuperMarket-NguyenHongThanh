using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    [Route("api/ado-products")]
    [ApiController]
    public class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AdoProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // 1. TRA CỨU MÃ VẠCH SIÊU TỐC (CONNECTED MODE - MySqlDataReader)
        // GET: api/ado-products/barcode/8936001001
        // =========================================================================
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetProductByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return BadRequest(new { message = "Mã vạch không được để trống!" });

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE Barcode = @Barcode";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Barcode", barcode.Trim());

                    try
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var productDto = new ProductLookupDto
                                {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                                };
                                return Ok(productDto);
                            }
                        }
                    }
                    catch (MySqlException ex)
                    {
                        return StatusCode(500, new { message = "Lỗi truy vấn MySQL: " + ex.Message });
                    }
                }
            }

            return NotFound(new { message = $"Không tìm thấy nông sản Đà Lạt Farm có mã vạch: {barcode}" });
        }

        // =========================================================================
        // 2. TẢI DANH SÁCH LƯU ĐỆM (DISCONNECTED MODE - DataTable & MySqlDataAdapter)
        // GET: api/ado-products/disconnected-cache
        // =========================================================================
        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable productTable = new DataTable("CachedProducts");

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 ORDER BY ProductId ASC";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                {
                    adapter.Fill(productTable);
                }
            }

            var resultList = new List<ProductLookupDto>();
            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    Barcode = row["Barcode"].ToString() ?? string.Empty,
                    ProductName = row["ProductName"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(row["Price"]),
                    StockQuantity = Convert.ToInt32(row["StockQuantity"])
                });
            }

            return Ok(new
            {
                totalLoaded = productTable.Rows.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        // =========================================================================
        // 3. BÀI TẬP 2.1: LỌC SẢN PHẨM SẮP HẾT KHO (MySqlDataReader)
        // GET: api/ado-products/filter-stock?minStock=50
        // =========================================================================
        [HttpGet("filter-stock")]
        public IActionResult FilterLowStock([FromQuery] int minStock = 50)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var list = new List<ProductLookupDto>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE StockQuantity <= @MinStock
                                 ORDER BY StockQuantity ASC";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MinStock", minStock);
                    connection.Open();

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ProductLookupDto
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                Price = Convert.ToDecimal(reader["Price"]),
                                StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                            });
                        }
                    }
                }
            }

            return Ok(new
            {
                threshold = minStock,
                totalWarning = list.Count,
                data = list
            });
        }

        // =========================================================================
        // 4. BÀI TẬP 2.2: ĐẾM SỐ LƯỢNG SẢN PHẨM THEO DANH MỤC (DataTable)
        // GET: api/ado-products/category-counts
        // =========================================================================
        [HttpGet("category-counts")]
        public IActionResult GetProductCountsByCategory()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable table = new DataTable("CategoryCounts");

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                string query = @"SELECT c.CategoryId, c.CategoryName, COUNT(p.ProductId) AS TotalProducts
                                 FROM Categories c
                                 LEFT JOIN Products p ON c.CategoryId = p.CategoryId
                                 GROUP BY c.CategoryId, c.CategoryName
                                 ORDER BY c.CategoryId ASC";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }

            var result = new List<object>();
            foreach (DataRow row in table.Rows)
            {
                result.Add(new
                {
                    categoryId = Convert.ToInt32(row["CategoryId"]),
                    categoryName = row["CategoryName"].ToString() ?? string.Empty,
                    totalProducts = Convert.ToInt32(row["TotalProducts"])
                });
            }

            return Ok(result);
        }
    }
}