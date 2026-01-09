using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanDienThoai.Models
{
    public class NhanVien
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string SDT { get; set; }
        // Cột mới (Giả định)
        public string ChucVu { get; set; }

        // THÊM TRƯỜNG MỚI
        public string AnhDaiDienURL { get; set; }
    }
}