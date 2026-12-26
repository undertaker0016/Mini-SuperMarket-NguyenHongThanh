using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // 1. THANH TOÁN POS ĐA BẢNG BỌC TRONG MySqlTransaction (CHUẨN ACID)
        // POST: api/checkout
        // =========================================================================
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] PosCheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });

            if (string.IsNullOrWhiteSpace(request.CashierUsername))
                return BadRequest(new { message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    decimal totalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
                    int totalItems = request.Items.Sum(i => i.Quantity);
                    int rewardPoints = (int)(totalAmount / 10000);
                    string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";

                    // BƯỚC 1: Tạo hóa đơn trong bảng Orders và lấy OrderId tự tăng (MySQL)
                    string insertOrderSql = @"
                        INSERT INTO Orders (OrderCode, CreatedAt, TotalAmount, CashierUsername, CustomerId)
                        VALUES (@OrderCode, NOW(), @TotalAmount, @CashierUsername, @CustomerId);
                        SELECT LAST_INSERT_ID();";

                    int orderId;
                    using (MySqlCommand cmdOrder = new MySqlCommand(insertOrderSql, connection, transaction))
                    {
                        cmdOrder.Parameters.AddWithValue("@OrderCode", orderCode);
                        cmdOrder.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        cmdOrder.Parameters.AddWithValue("@CashierUsername", request.CashierUsername.Trim());
                        cmdOrder.Parameters.AddWithValue("@CustomerId",
                            request.CustomerId.HasValue ? request.CustomerId.Value : DBNull.Value);

                        orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                    }

                    // BƯỚC 2 & 3: Kiểm tra tồn kho, lưu OrderDetails, trừ StockQuantity
                    foreach (var item in request.Items)
                    {
                        if (item.Quantity <= 0)
                            throw new InvalidOperationException($"Số lượng mua của SP ID {item.ProductId} phải lớn hơn 0!");

                        string checkStockSql = "SELECT StockQuantity, ProductName FROM Products WHERE ProductId = @ProductId";
                        int currentStock;
                        string productName;

                        using (MySqlCommand cmdCheck = new MySqlCommand(checkStockSql, connection, transaction))
                        {
                            cmdCheck.Parameters.AddWithValue("@ProductId", item.ProductId);
                            using (MySqlDataReader reader = cmdCheck.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");

                                currentStock = Convert.ToInt32(reader["StockQuantity"]);
                                productName = reader["ProductName"].ToString() ?? string.Empty;
                            }
                        }

                        if (currentStock < item.Quantity)
                        {
                            throw new InvalidOperationException(
                                $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                                $"(Tồn kho thực tế: {currentStock}, Yêu cầu mua: {item.Quantity})");
                        }

                        string insertDetailSql = @"
                            INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, TotalPrice)
                            VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @TotalPrice)";

                        using (MySqlCommand cmdDetail = new MySqlCommand(insertDetailSql, connection, transaction))
                        {
                            cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                            cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                            cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                            cmdDetail.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                            cmdDetail.Parameters.AddWithValue("@TotalPrice", item.Quantity * item.UnitPrice);
                            cmdDetail.ExecuteNonQuery();
                        }

                        string updateStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity - @Qty
                            WHERE ProductId = @ProductId";

                        using (MySqlCommand cmdStock = new MySqlCommand(updateStockSql, connection, transaction))
                        {
                            cmdStock.Parameters.AddWithValue("@Qty", item.Quantity);
                            cmdStock.Parameters.AddWithValue("@ProductId", item.ProductId);
                            cmdStock.ExecuteNonQuery();
                        }
                    }

                    // BƯỚC 4: Cộng điểm tích lũy cho khách hàng (nếu có CustomerId)
                    if (request.CustomerId.HasValue && rewardPoints > 0)
                    {
                        string updatePointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = RewardPoints + @Points
                            WHERE CustomerId = @CustomerId";

                        using (MySqlCommand cmdCustomer = new MySqlCommand(updatePointsSql, connection, transaction))
                        {
                            cmdCustomer.Parameters.AddWithValue("@Points", rewardPoints);
                            cmdCustomer.Parameters.AddWithValue("@CustomerId", request.CustomerId.Value);
                            cmdCustomer.ExecuteNonQuery();
                        }
                    }

                    // BƯỚC 5: Xác nhận lưu vĩnh viễn (Commit)
                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        message = "Thanh toán hóa đơn POS Đà Lạt Farm thành công!",
                        orderId,
                        orderCode,
                        totalItems,
                        totalAmount,
                        rewardPointsAdded = rewardPoints
                    });
                }
                catch (Exception ex)
                {
                    // BƯỚC 6: Hoàn tác toàn bộ dữ liệu khi có lỗi (Rollback)
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi nghiêm trọng khi Rollback: " + rollbackEx.Message
                        });
                    }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                        errorDetail = ex.Message
                    });
                }
            }
        }

        // =========================================================================
        // 2. BÀI TẬP MỞ RỘNG TIẾT 5: HỦY ĐƠN HÀNG & HOÀN TRẢ TỒN KHO (TRANSACTION)
        // DELETE: api/checkout/cancel/{orderId}
        // =========================================================================
        [HttpDelete("cancel/{orderId}")]
        public IActionResult CancelOrder(int orderId)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1. Lấy thông tin hóa đơn
                    string getOrderSql = "SELECT CustomerId, TotalAmount FROM Orders WHERE OrderId = @OrderId";
                    int? customerId = null;
                    int pointsToDeduct = 0;

                    using (MySqlCommand cmdGet = new MySqlCommand(getOrderSql, connection, transaction))
                    {
                        cmdGet.Parameters.AddWithValue("@OrderId", orderId);
                        using (MySqlDataReader reader = cmdGet.ExecuteReader())
                        {
                            if (!reader.Read())
                                throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");

                            if (reader["CustomerId"] != DBNull.Value)
                                customerId = Convert.ToInt32(reader["CustomerId"]);

                            decimal totalAmount = Convert.ToDecimal(reader["TotalAmount"]);
                            pointsToDeduct = (int)(totalAmount / 10000);
                        }
                    }

                    // 2. Lấy danh sách mặt hàng để hoàn trả tồn kho
                    var itemsToRestore = new List<(int ProductId, int Quantity)>();
                    string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";

                    using (MySqlCommand cmdDetails = new MySqlCommand(getDetailsSql, connection, transaction))
                    {
                        cmdDetails.Parameters.AddWithValue("@OrderId", orderId);
                        using (MySqlDataReader reader = cmdDetails.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                itemsToRestore.Add((
                                    Convert.ToInt32(reader["ProductId"]),
                                    Convert.ToInt32(reader["Quantity"])
                                ));
                            }
                        }
                    }

                    // 3. Cộng trả tồn kho trong bảng Products
                    foreach (var item in itemsToRestore)
                    {
                        string restoreStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity + @Qty
                            WHERE ProductId = @ProductId";

                        using (MySqlCommand cmdRestore = new MySqlCommand(restoreStockSql, connection, transaction))
                        {
                            cmdRestore.Parameters.AddWithValue("@Qty", item.Quantity);
                            cmdRestore.Parameters.AddWithValue("@ProductId", item.ProductId);
                            cmdRestore.ExecuteNonQuery();
                        }
                    }

                    // 4. Trừ lại điểm thưởng của khách hàng
                    if (customerId.HasValue && pointsToDeduct > 0)
                    {
                        string deductPointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = CASE
                                WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                                ELSE 0
                            END
                            WHERE CustomerId = @CustomerId";

                        using (MySqlCommand cmdDeduct = new MySqlCommand(deductPointsSql, connection, transaction))
                        {
                            cmdDeduct.Parameters.AddWithValue("@Pts", pointsToDeduct);
                            cmdDeduct.Parameters.AddWithValue("@CustomerId", customerId.Value);
                            cmdDeduct.ExecuteNonQuery();
                        }
                    }

                    // 5. Xóa chi tiết hóa đơn trước, rồi xóa hóa đơn tổng
                    using (MySqlCommand cmdDelDetails = new MySqlCommand("DELETE FROM OrderDetails WHERE OrderId = @OrderId", connection, transaction))
                    {
                        cmdDelDetails.Parameters.AddWithValue("@OrderId", orderId);
                        cmdDelDetails.ExecuteNonQuery();
                    }

                    using (MySqlCommand cmdDelOrder = new MySqlCommand("DELETE FROM Orders WHERE OrderId = @OrderId", connection, transaction))
                    {
                        cmdDelOrder.Parameters.AddWithValue("@OrderId", orderId);
                        cmdDelOrder.ExecuteNonQuery();
                    }

                    // 6. Commit
                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả tồn kho vào MySQL!"
                    });
                }
                catch (Exception ex)
                {
                    try { transaction.Rollback(); } catch { }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                        errorDetail = ex.Message
                    });
                }
            }
        }
    }
}