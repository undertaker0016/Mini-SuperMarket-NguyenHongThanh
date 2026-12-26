using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai2_CapNhatTonKho_NonQuery
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 2: CẬP NHẬT TỒN KHO AN TOÀN (ExecuteNonQuery + Parameter) ===");

            Console.Write("Nhập ProductId cần cập nhật: ");
            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("-> ProductId không hợp lệ.");
                return;
            }

            Console.Write("Nhập số lượng tồn kho mới: ");
            if (!int.TryParse(Console.ReadLine(), out int newStock) || newStock < 0)
            {
                Console.WriteLine("-> Số lượng tồn kho phải là số nguyên >= 0.");
                return;
            }

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                try
                {
                    string updateSql = @"UPDATE Products
                                         SET StockQuantity = @Stock
                                         WHERE ProductId = @Id";

                    using (MySqlCommand command = new MySqlCommand(updateSql, connection))
                    {
                        command.Parameters.Add("@Stock", MySqlDbType.Int32).Value = newStock;
                        command.Parameters.Add("@Id", MySqlDbType.Int32).Value = productId;

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine($"-> Thành công: SP ID={productId} -> Tồn kho={newStock} ({rowsAffected} dòng).");
                        else
                            Console.WriteLine($"-> Không tìm thấy sản phẩm có ID={productId}.");
                    }
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine($"[LỖI MYSQL]: {ex.Message}");
                }
            }
        }
    }
}