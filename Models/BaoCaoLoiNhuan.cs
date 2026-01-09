using System;

namespace QuanLyBanDienThoai.Models
{
    /// <summary>
    /// Model để chứa dữ liệu báo cáo Lợi nhuận/Doanh thu
    /// </summary>
    public class BaoCaoLoiNhuan
    {
        public string ThoiGian { get; set; } // Ngày, Tháng, hoặc Năm
        public decimal DoanhThu { get; set; } // Tổng (SoLuong * GiaBan)
        public decimal ChiPhi { get; set; }  // Tổng (SoLuong * GiaNhapLucBan)
        public decimal LoiNhuan { get; set; } // DoanhThu - ChiPhi
    }
}