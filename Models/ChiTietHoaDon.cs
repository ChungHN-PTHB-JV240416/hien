using System;

namespace QuanLyBanDienThoai.Models
{
    public class ChiTietHoaDon
    {
        public string MaCTHD { get; set; }
        public string MaHD { get; set; }
        public string MaDT { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaBan { get; set; }
        public decimal ThanhTien { get; set; } // Được CSDL tự tính

        // --- (BẮT ĐẦU CODE MỚI) ---
        public decimal GiaNhapLucBan { get; set; }
        // --- (KẾT THÚC CODE MỚI) ---

        // Thuộc tính bổ sung
        public string TenDT { get; set; }
    }
}