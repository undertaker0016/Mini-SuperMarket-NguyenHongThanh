using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai4_DemoTransaction_Rollback
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 4 (TIẾT 4): KIỂM CHỨNG ROLLBACK VỚI MySqlTransaction ===");

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                connection.Open();
                MySqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Console.WriteLine("-> Bắt đầu phiên giao dịch...");

                    // Bước 1: Trừ 5 đơn vị tồn kho SP ID = 1
                    string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                    using (MySqlCommand cmd1 = new MySqlCommand(sqlStep1, connection, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@Qty", 5);
                        cmd1.Parameters.AddWithValue("@Id", 1);
                        int r1 = cmd1.ExecuteNonQuery();
                        Console.WriteLine($"-> Bước 1: Đã trừ tạm 5 đơn vị tồn kho SP 1 (rows={r1}).");
                    }

                    // Bước 2: Giả lập lỗi ở mặt hàng thứ 2 bị hết kho
                    Console.WriteLine("-> Bước 2: Giả lập tình huống mặt hàng thứ 2 hết kho...");
                    throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                    transaction.Rollback();
                    Console.WriteLine("-> [HỆ THỐNG]: Đã gọi transaction.Rollback()!");
                    Console.WriteLine("-> Tồn kho SP 1 trong MySQL vẫn giữ nguyên như ban đầu.");
                }
            }
        }
    }
}