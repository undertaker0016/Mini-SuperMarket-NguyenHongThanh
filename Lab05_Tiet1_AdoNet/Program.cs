using System;
using System.Text;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = Encoding.UTF8;

string connString = "Server=localhost;Port=3306;Database=NguyenHongThanh_DaLatFarmDb;Uid=root;Pwd=;";

while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET MYSQL - BUỔI 5 (ĐÀ LẠT FARM) ---");
    Console.WriteLine("1. Bài 1 (Tiết 1): Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Bài 2 (Tiết 1): Cập nhật tồn kho (ExecuteNonQuery + Parameter)");
    Console.WriteLine("3. Bài 3 (Tiết 1): Đọc danh sách sản phẩm (MySqlDataReader)");
    Console.WriteLine("4. Bài 4 (Tiết 4): Demo Transaction & Rollback (MySqlTransaction)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    string? choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1": Bai1_DemSanPham_Scalar.Run(connString); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(connString); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(connString); break;
        case "4": Bai4_DemoTransaction_Rollback.Run(connString); break;
        case "0": return;
        default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
    }
}