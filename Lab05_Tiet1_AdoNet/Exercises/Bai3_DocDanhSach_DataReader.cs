using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai3_DocDanhSach_DataReader
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 3: DUYỆT DANH SÁCH SẢN PHẨM (MySqlDataReader) ===");

            using (MySqlConnection connection = new MySqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            Console.WriteLine(new string('-', 95));
                            Console.WriteLine($"{"MÃ SP",-6} | {"MÃ VẠCH",-14} | {"TÊN SẢN PHẨM",-42} | {"ĐƠN GIÁ",12} | {"TỒN",6}");
                            Console.WriteLine(new string('-', 95));

                            int count = 0;
                            while (reader.Read())
                            {
                                count++;
                                int id = reader.GetInt32("ProductId");
                                string barcode = reader["Barcode"] == DBNull.Value ? "" : reader["Barcode"].ToString()!;
                                string name = reader["ProductName"] == DBNull.Value ? "" : reader["ProductName"].ToString()!;
                                decimal price = reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]);
                                int stock = reader["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StockQuantity"]);

                                Console.WriteLine($"{id,-6} | {barcode,-14} | {name,-42} | {price,12:N0} | {stock,6}");
                            }

                            Console.WriteLine(new string('-', 95));
                            Console.WriteLine($"-> Đã đọc thành công {count} mặt hàng.");
                        }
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