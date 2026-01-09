using System;

namespace QuanLyBanDienThoai.Models
{
    public class DienThoai
    {
        public string MaDT { get; set; }
        public string TenDT { get; set; }
        public string MaHangSX { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public string MoTa { get; set; }
        public string HinhAnhURL { get; set; }

        // --- (BẮT ĐẦU CODE MỚI) ---
        public decimal GiaNhap { get; set; }
        // --- (KẾT THÚC CODE MỚI) ---

        // Thuộc tính bổ sung
        public string TenHangSX { get; set; }
    }
}