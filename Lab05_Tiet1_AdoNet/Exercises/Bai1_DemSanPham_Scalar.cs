using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai1_DemSanPham_Scalar
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 1: ĐẾM TỔNG SỐ MẶT HÀNG (ExecuteScalar - MySQL) ===");

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                try
                {
                    string query = "SELECT COUNT(*) FROM Products";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        connection.Open();
                        Console.WriteLine("-> Đã kết nối MySQL (NguyenHongThanh_DaLatFarmDb).");

                        object? result = command.ExecuteScalar();
                        int totalCount = (result == null || result == DBNull.Value)
                            ? 0 : Convert.ToInt32(result);

                        Console.WriteLine($"-> Tổng số mặt hàng Đà Lạt Farm trong kho: {totalCount} sản phẩm.");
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