using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyBanDienThoai.Models;

namespace QuanLyBanDienThoai.Data
{
    public class DataAccess
    {
        public DataAccess() { }

        // --- 1. HANG SAN XUAT (Manufacturer) ---
        public List<HangSanXuat> GetHangSanXuats()
        {
            List<HangSanXuat> list = new List<HangSanXuat>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT MaHangSX, TenHangSX FROM HangSanXuat";
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new HangSanXuat
                        {
                            MaHangSX = reader["MaHangSX"].ToString(),
                            TenHangSX = reader["TenHangSX"].ToString()
                        });
                    }
                }
                catch (Exception ex) { throw new Exception("Lỗi lấy danh sách hãng: " + ex.Message); }
            }
            return list;
        }

        public void AddHangSanXuat(HangSanXuat hsx)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "INSERT INTO HangSanXuat (MaHangSX, TenHangSX) VALUES (@MaHangSX, @TenHangSX)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHangSX", hsx.MaHangSX);
                cmd.Parameters.AddWithValue("@TenHangSX", hsx.TenHangSX);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi thêm hãng: " + ex.Message); }
            }
        }

        public void UpdateHangSanXuat(HangSanXuat hsx)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "UPDATE HangSanXuat SET TenHangSX = @TenHangSX WHERE MaHangSX = @MaHangSX";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenHangSX", hsx.TenHangSX);
                cmd.Parameters.AddWithValue("@MaHangSX", hsx.MaHangSX);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi cập nhật hãng: " + ex.Message); }
            }
        }

        public void DeleteHangSanXuat(string maHangSX)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM HangSanXuat WHERE MaHangSX = @MaHangSX";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHangSX", maHangSX);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi xóa hãng (có thể do ràng buộc dữ liệu): " + ex.Message); }
            }
        }

        // --- 2. DIEN THOAI (Product) ---
        public List<DienThoai> GetDienThoais()
        {
            List<DienThoai> list = new List<DienThoai>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"SELECT dt.MaDT, dt.TenDT, dt.MaHangSX, hsx.TenHangSX, 
                                         dt.GiaBan, dt.SoLuongTon, dt.MoTa, dt.HinhAnhURL, dt.GiaNhap
                                   FROM DienThoai dt
                                   LEFT JOIN HangSanXuat hsx ON dt.MaHangSX = hsx.MaHangSX";
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new DienThoai
                        {
                            MaDT = reader["MaDT"].ToString(),
                            TenDT = reader["TenDT"].ToString(),
                            MaHangSX = reader["MaHangSX"] == DBNull.Value ? "" : reader["MaHangSX"].ToString(),
                            TenHangSX = reader["TenHangSX"] == DBNull.Value ? "" : reader["TenHangSX"].ToString(),
                            GiaBan = Convert.ToDecimal(reader["GiaBan"]),
                            SoLuongTon = Convert.ToInt32(reader["SoLuongTon"]),
                            MoTa = reader["MoTa"] == DBNull.Value ? "" : reader["MoTa"].ToString(),
                            HinhAnhURL = reader["HinhAnhURL"] == DBNull.Value ? "" : reader["HinhAnhURL"].ToString(),
                            GiaNhap = reader["GiaNhap"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["GiaNhap"])
                        });
                    }
                }
                catch (Exception ex) { throw new Exception("Lỗi lấy danh sách điện thoại: " + ex.Message); }
            }
            return list;
        }

        public void AddDienThoai(DienThoai dt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"INSERT INTO DienThoai (MaDT, TenDT, MaHangSX, GiaBan, SoLuongTon, MoTa, HinhAnhURL, GiaNhap)
                                     VALUES (@MaDT, @TenDT, @MaHangSX, @GiaBan, @SoLuongTon, @MoTa, @HinhAnhURL, @GiaNhap)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaDT", dt.MaDT);
                cmd.Parameters.AddWithValue("@TenDT", dt.TenDT);
                cmd.Parameters.AddWithValue("@MaHangSX", string.IsNullOrEmpty(dt.MaHangSX) ? (object)DBNull.Value : dt.MaHangSX);
                cmd.Parameters.AddWithValue("@GiaBan", dt.GiaBan);
                cmd.Parameters.AddWithValue("@SoLuongTon", dt.SoLuongTon);
                cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(dt.MoTa) ? (object)DBNull.Value : dt.MoTa);
                cmd.Parameters.AddWithValue("@HinhAnhURL", string.IsNullOrEmpty(dt.HinhAnhURL) ? (object)DBNull.Value : dt.HinhAnhURL);
                cmd.Parameters.AddWithValue("@GiaNhap", dt.GiaNhap);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi thêm điện thoại: " + ex.Message); }
            }
        }

        public void UpdateDienThoai(DienThoai dt)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = @"UPDATE DienThoai 
                                     SET TenDT = @TenDT, MaHangSX = @MaHangSX, GiaBan = @GiaBan, 
                                         SoLuongTon = @SoLuongTon, MoTa = @MoTa, HinhAnhURL = @HinhAnhURL,
                                         GiaNhap = @GiaNhap
                                     WHERE MaDT = @MaDT";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenDT", dt.TenDT);
                cmd.Parameters.AddWithValue("@MaHangSX", string.IsNullOrEmpty(dt.MaHangSX) ? (object)DBNull.Value : dt.MaHangSX);
                cmd.Parameters.AddWithValue("@GiaBan", dt.GiaBan);
                cmd.Parameters.AddWithValue("@SoLuongTon", dt.SoLuongTon);
                cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrEmpty(dt.MoTa) ? (object)DBNull.Value : dt.MoTa);
                cmd.Parameters.AddWithValue("@HinhAnhURL", string.IsNullOrEmpty(dt.HinhAnhURL) ? (object)DBNull.Value : dt.HinhAnhURL);
                cmd.Parameters.AddWithValue("@GiaNhap", dt.GiaNhap);
                cmd.Parameters.AddWithValue("@MaDT", dt.MaDT);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi cập nhật điện thoại: " + ex.Message); }
            }
        }

        public void DeleteDienThoai(string maDT)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM DienThoai WHERE MaDT = @MaDT";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaDT", maDT);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi xóa điện thoại: " + ex.Message); }
            }
        }

        // --- 3. KHACH HANG (Customer) & LOGIN ---
        public List<KhachHang> GetKhachHangs()
        {
            List<KhachHang> list = new List<KhachHang>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT MaKH, TenKH, SDT, DiaChi, Email, AnhDaiDienURL, NgayTao, TrangThai FROM KhachHang";
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new KhachHang
                        {
                            MaKH = reader["MaKH"].ToString(),
                            TenKH = reader["TenKH"].ToString(),
                            SDT = reader["SDT"] == DBNull.Value ? "" : reader["SDT"].ToString(),
                            DiaChi = reader["DiaChi"] == DBNull.Value ? "" : reader["DiaChi"].ToString(),
                            Email = reader["Email"] == DBNull.Value ? "" : reader["Email"].ToString(),
                            AnhDaiDienURL = reader["AnhDaiDienURL"] == DBNull.Value ? "" : reader["AnhDaiDienURL"].ToString(),
                            NgayTao = reader["NgayTao"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["NgayTao"]),
                            TrangThai = reader["TrangThai"] == DBNull.Value ? "Active" : reader["TrangThai"].ToString()
                        });
                    }
                }
                catch (Exception ex) { throw new Exception("Lỗi lấy danh sách khách hàng: " + ex.Message); }
            }
            return list;
        }

        public void AddKhachHang(KhachHang kh)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "INSERT INTO KhachHang (MaKH, TenKH, SDT, DiaChi, Email, MatKhau, AnhDaiDienURL, NgayTao, TrangThai) VALUES (@MaKH, @TenKH, @SDT, @DiaChi, @Email, @MatKhau, @AnhDaiDienURL, @NgayTao, @TrangThai)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
                cmd.Parameters.AddWithValue("@TenKH", kh.TenKH);
                cmd.Parameters.AddWithValue("@SDT", string.IsNullOrEmpty(kh.SDT) ? (object)DBNull.Value : kh.SDT);
                cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrEmpty(kh.DiaChi) ? (object)DBNull.Value : kh.DiaChi);
                cmd.Parameters.AddWithValue("@Email", kh.Email);
                cmd.Parameters.AddWithValue("@MatKhau", kh.MatKhau);
                cmd.Parameters.AddWithValue("@AnhDaiDienURL", string.IsNullOrEmpty(kh.AnhDaiDienURL) ? (object)DBNull.Value : kh.AnhDaiDienURL);
                cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);
                cmd.Parameters.AddWithValue("@TrangThai", "Active");
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi thêm khách hàng: " + ex.Message); }
            }
        }

        public void UpdateKhachHang(KhachHang kh)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "UPDATE KhachHang SET TenKH = @TenKH, SDT = @SDT, DiaChi = @DiaChi, Email = @Email, AnhDaiDienURL = @AnhDaiDienURL WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenKH", kh.TenKH);
                cmd.Parameters.AddWithValue("@SDT", string.IsNullOrEmpty(kh.SDT) ? (object)DBNull.Value : kh.SDT);
                cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrEmpty(kh.DiaChi) ? (object)DBNull.Value : kh.DiaChi);
                cmd.Parameters.AddWithValue("@Email", kh.Email);
                cmd.Parameters.AddWithValue("@AnhDaiDienURL", string.IsNullOrEmpty(kh.AnhDaiDienURL) ? (object)DBNull.Value : kh.AnhDaiDienURL);
                cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi cập nhật khách hàng: " + ex.Message); }
            }
        }

        public void UpdateKhachHangStatus(string maKH, string status)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "UPDATE KhachHang SET TrangThai = @TrangThai WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TrangThai", status);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi cập nhật trạng thái khách hàng: " + ex.Message); }
            }
        }

        public void DeleteKhachHang(string maKH)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi xóa khách hàng: " + ex.Message); }
            }
        }

        // --- 4. LOGIN & REGISTER ---
        public void RegisterUser(KhachHang kh)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                kh.MaKH = $"KH_{DateTime.Now.Ticks}";
                string query = "INSERT INTO KhachHang (MaKH, TenKH, Email, MatKhau, NgayTao, TrangThai) VALUES (@MaKH, @TenKH, @Email, @MatKhau, @NgayTao, @TrangThai)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
                cmd.Parameters.AddWithValue("@TenKH", kh.TenKH);
                cmd.Parameters.AddWithValue("@Email", kh.Email);
                cmd.Parameters.AddWithValue("@MatKhau", kh.MatKhau);
                cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);
                cmd.Parameters.AddWithValue("@TrangThai", "Active");
                try { conn.Open(); cmd.ExecuteNonQuery(); }
                catch (Exception ex) { throw new Exception("Lỗi đăng ký: " + ex.Message); }
            }
        }

        public KhachHang LoginUser(string email, string password)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT * FROM KhachHang WHERE Email = @Email AND MatKhau = @MatKhau";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@MatKhau", password);
                try
                {
                    conn.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    if (r.Read())
                    {
                        return new KhachHang
                        {
                            MaKH = r["MaKH"].ToString(),
                            TenKH = r["TenKH"].ToString(),
                            SDT = r["SDT"] == DBNull.Value ? "" : r["SDT"].ToString(),
                            DiaChi = r["DiaChi"] == DBNull.Value ? "" : r["DiaChi"].ToString(),
                            Email = r["Email"].ToString(),
                            MatKhau = r["MatKhau"].ToString(),
                            AnhDaiDienURL = r["AnhDaiDienURL"] == DBNull.Value ? "" : r["AnhDaiDienURL"].ToString(),
                            TrangThai = r["TrangThai"] == DBNull.Value ? "Active" : r["TrangThai"].ToString()
                        };
                    }
                    return null;
                }
                catch (Exception ex) { throw new Exception("Lỗi đăng nhập user: " + ex.Message); }
            }
        }

        public TaiKhoan LoginAdmin(string tenDangNhap, string matKhau)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @User AND MatKhau = @Pass";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@User", tenDangNhap);
                cmd.Parameters.AddWithValue("@Pass", matKhau);
                try
                {
                    conn.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    if (r.Read())
                    {
                        return new TaiKhoan { TenDangNhap = r["TenDangNhap"].ToString(), MaNV = r["MaNV"].ToString(), Quyen = r["Quyen"].ToString() };
                    }
                    return null;
                }
                catch (Exception ex) { throw new Exception("Lỗi login admin: " + ex.Message); }
            }
        }

        // --- 5. NHAN VIEN ---
        public NhanVien GetNhanVienByMaNV(string maNV)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT * FROM NhanVien WHERE MaNV = @MaNV";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                try
                {
                    conn.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    if (r.Read())
                    {
                        return new NhanVien
                        {
                            MaNV = r["MaNV"].ToString(),
                            TenNV = r["TenNV"].ToString(),
                            SDT = r["SDT"] == DBNull.Value ? "" : r["SDT"].ToString(),
                            ChucVu = r["ChucVu"] == DBNull.Value ? "" : r["ChucVu"].ToString(),
                            AnhDaiDienURL = r["AnhDaiDienURL"] == DBNull.Value ? "" : r["AnhDaiDienURL"].ToString()
                        };
                    }
                    return null;
                }
                catch (Exception ex) { throw new Exception("Lỗi lấy thông tin NV: " + ex.Message); }
            }
        }

        public List<NhanVien> GetNhanViens()
        {
            List<NhanVien> list = new List<NhanVien>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "SELECT * FROM NhanVien";
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        list.Add(new NhanVien
                        {
                            MaNV = r["MaNV"].ToString(),
                            TenNV = r["TenNV"].ToString(),
                            SDT = r["SDT"] == DBNull.Value ? "" : r["SDT"].ToString(),
                            ChucVu = r["ChucVu"] == DBNull.Value ? "" : r["ChucVu"].ToString(),
                            AnhDaiDienURL = r["AnhDaiDienURL"] == DBNull.Value ? "" : r["AnhDaiDienURL"].ToString()
                        });
                    }
                }
                catch (Exception ex) { throw new Exception("Lỗi lấy DS nhân viên: " + ex.Message); }
            }
            return list;
        }

        public void AddNhanVien(NhanVien nv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "INSERT INTO NhanVien (MaNV, TenNV, SDT, ChucVu, AnhDaiDienURL) VALUES (@MaNV, @TenNV, @SDT, @ChucVu, @Anh)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
                cmd.Parameters.AddWithValue("@TenNV", nv.TenNV);
                cmd.Parameters.AddWithValue("@SDT", nv.SDT);
                cmd.Parameters.AddWithValue("@ChucVu", nv.ChucVu);
                cmd.Parameters.AddWithValue("@Anh", string.IsNullOrEmpty(nv.AnhDaiDienURL) ? (object)DBNull.Value : nv.AnhDaiDienURL);
                try { conn.Open(); cmd.ExecuteNonQuery(); } catch (Exception ex) { throw new Exception("Lỗi thêm NV: " + ex.Message); }
            }
        }

        public void UpdateNhanVien(NhanVien nv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "UPDATE NhanVien SET TenNV=@TenNV, SDT=@SDT, ChucVu=@ChucVu, AnhDaiDienURL=@Anh WHERE MaNV=@MaNV";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenNV", nv.TenNV);
                cmd.Parameters.AddWithValue("@SDT", nv.SDT);
                cmd.Parameters.AddWithValue("@ChucVu", nv.ChucVu);
                cmd.Parameters.AddWithValue("@Anh", string.IsNullOrEmpty(nv.AnhDaiDienURL) ? (object)DBNull.Value : nv.AnhDaiDienURL);
                cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
                try { conn.Open(); cmd.ExecuteNonQuery(); } catch (Exception ex) { throw new Exception("Lỗi cập nhật NV: " + ex.Message); }
            }
        }

        public void DeleteNhanVien(string maNV)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "DELETE FROM NhanVien WHERE MaNV=@MaNV";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                try { conn.Open(); cmd.ExecuteNonQuery(); } catch (Exception ex) { throw new Exception("Lỗi xóa NV: " + ex.Message); }
            }
        }

        public List<TaiKhoan> GetTaiKhoans()
        {
            List<TaiKhoan> list = new List<TaiKhoan>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM TaiKhoan", conn);
                try
                {
                    conn.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        list.Add(new TaiKhoan { TenDangNhap = r["TenDangNhap"].ToString(), MaNV = r["MaNV"].ToString(), Quyen = r["Quyen"].ToString() });
                    }
                }
                catch (Exception ex) { throw new Exception(ex.Message); }
            }
            return list;
        }

        public void AddTaiKhoan(TaiKhoan tk)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string query = "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MaNV, Quyen) VALUES (@User, @Pass, @MaNV, @Quyen)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@User", tk.TenDangNhap);
                cmd.Parameters.AddWithValue("@Pass", tk.MatKhau);
                cmd.Parameters.AddWithValue("@MaNV", tk.MaNV);
                cmd.Parameters.AddWithValue("@Quyen", tk.Quyen);
                try { conn.Open(); cmd.ExecuteNonQuery(); } catch (Exception ex) { throw new Exception(ex.Message); }
            }
        }

        public void DeleteTaiKhoan(string user)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM TaiKhoan WHERE TenDangNhap=@User", conn);
                cmd.Parameters.AddWithValue("@User", user);
                try { conn.Open(); cmd.ExecuteNonQuery(); } catch (Exception ex) { throw new Exception(ex.Message); }
            }
        }

        public void ResetMatKhau(string user, string newPass)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE TaiKhoan SET MatKhau=@Pass WHERE TenDangNhap=@User", conn);
                cmd.Parameters.AddWithValue("@User", user);
                cmd.Parameters.AddWithValue("@Pass", newPass);
                try { conn.Open(); cmd.ExecuteNonQuery(); } catch (Exception ex) { throw new Exception(ex.Message); }
            }
        }

        public bool CheckEmailExists(string email)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM KhachHang WHERE Email=@E", conn);
                cmd.Parameters.AddWithValue("@E", email);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public bool KiemTraMatKhauCu(string email, string pass)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM KhachHang WHERE Email=@E AND MatKhau=@P", conn);
                cmd.Parameters.AddWithValue("@E", email);
                cmd.Parameters.AddWithValue("@P", pass);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void DoiMatKhau(string email, string newPass)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE KhachHang SET MatKhau=@P WHERE Email=@E", conn);
                cmd.Parameters.AddWithValue("@E", email);
                cmd.Parameters.AddWithValue("@P", newPass);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // --- 5. CART & INVOICE (CHI TIET GIO HANG) ---
        public string GetOrCreateCart(string maKH)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string queryFind = "SELECT MaHD FROM HoaDon WHERE MaKH = @MaKH AND TrangThai = N'TrongGioHang'";
                SqlCommand cmdFind = new SqlCommand(queryFind, conn);
                cmdFind.Parameters.AddWithValue("@MaKH", maKH);
                object result = cmdFind.ExecuteScalar();

                if (result != null) return result.ToString();

                string maHD = $"HD_{DateTime.Now.Ticks}";
                string queryCreate = "INSERT INTO HoaDon (MaHD, NgayLap, MaKH, TongTien, TrangThai) VALUES (@MaHD, GETDATE(), @MaKH, 0, N'TrongGioHang')";
                SqlCommand cmdCreate = new SqlCommand(queryCreate, conn);
                cmdCreate.Parameters.AddWithValue("@MaHD", maHD);
                cmdCreate.Parameters.AddWithValue("@MaKH", maKH);
                cmdCreate.ExecuteNonQuery();
                return maHD;
            }
        }

        public HoaDon GetCart(string maKH)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string q = "SELECT * FROM HoaDon WHERE MaKH=@Ma AND TrangThai=N'TrongGioHang'";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@Ma", maKH);
                conn.Open();
                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read()) return new HoaDon { MaHD = r["MaHD"].ToString(), MaKH = r["MaKH"].ToString(), TongTien = Convert.ToDecimal(r["TongTien"]) };
                return null;
            }
        }

        public void AddItemToCart(string maHD, DienThoai product, int quantity)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                // 1. Check if item exists
                string check = "SELECT MaCTHD, SoLuong FROM ChiTietHoaDon WHERE MaHD=@MaHD AND MaDT=@MaDT";
                SqlCommand cmdCheck = new SqlCommand(check, conn);
                cmdCheck.Parameters.AddWithValue("@MaHD", maHD);
                cmdCheck.Parameters.AddWithValue("@MaDT", product.MaDT);
                SqlDataReader r = cmdCheck.ExecuteReader();
                bool exists = r.Read();
                string maCTHD = exists ? r["MaCTHD"].ToString() : $"CTHD_{DateTime.Now.Ticks}";
                int currentQty = exists ? Convert.ToInt32(r["SoLuong"]) : 0;
                r.Close();

                if (currentQty + quantity > product.SoLuongTon) throw new Exception("Hết hàng");

                // 2. Upsert (QUAN TRỌNG: BỎ THANHTIEN KHỎI INSERT/UPDATE VÌ SQL TỰ TÍNH)
                if (exists)
                {
                    string update = "UPDATE ChiTietHoaDon SET SoLuong=@SL WHERE MaCTHD=@MaCTHD";
                    SqlCommand cmdUp = new SqlCommand(update, conn);
                    cmdUp.Parameters.AddWithValue("@SL", currentQty + quantity);
                    cmdUp.Parameters.AddWithValue("@MaCTHD", maCTHD);
                    cmdUp.ExecuteNonQuery();
                }
                else
                {
                    string insert = "INSERT INTO ChiTietHoaDon (MaCTHD, MaHD, MaDT, SoLuong, DonGiaBan, GiaNhapLucBan) VALUES (@ID, @HD, @DT, @SL, @DG, @GN)";
                    SqlCommand cmdIn = new SqlCommand(insert, conn);
                    cmdIn.Parameters.AddWithValue("@ID", maCTHD);
                    cmdIn.Parameters.AddWithValue("@HD", maHD);
                    cmdIn.Parameters.AddWithValue("@DT", product.MaDT);
                    cmdIn.Parameters.AddWithValue("@SL", quantity);
                    cmdIn.Parameters.AddWithValue("@DG", product.GiaBan);
                    cmdIn.Parameters.AddWithValue("@GN", product.GiaNhap);
                    cmdIn.ExecuteNonQuery();
                }

                // 3. Update Total (SQL tự tính ThanhTien rồi nên SUM là đúng)
                string updateTotal = "UPDATE HoaDon SET TongTien = (SELECT ISNULL(SUM(ThanhTien),0) FROM ChiTietHoaDon WHERE MaHD=@HD) WHERE MaHD=@HD";
                SqlCommand cmdTotal = new SqlCommand(updateTotal, conn);
                cmdTotal.Parameters.AddWithValue("@HD", maHD);
                cmdTotal.ExecuteNonQuery();
            }
        }

        public List<ChiTietHoaDon> GetChiTietHoaDons(string maHD)
        {
            List<ChiTietHoaDon> list = new List<ChiTietHoaDon>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string q = @"SELECT cthd.*, dt.TenDT FROM ChiTietHoaDon cthd JOIN DienThoai dt ON cthd.MaDT = dt.MaDT WHERE cthd.MaHD = @MaHD";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                conn.Open();
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new ChiTietHoaDon
                    {
                        MaCTHD = r["MaCTHD"].ToString(),
                        MaHD = r["MaHD"].ToString(),
                        MaDT = r["MaDT"].ToString(),
                        TenDT = r["TenDT"].ToString(),
                        SoLuong = Convert.ToInt32(r["SoLuong"]),
                        DonGiaBan = Convert.ToDecimal(r["DonGiaBan"]),
                        ThanhTien = Convert.ToDecimal(r["ThanhTien"])
                    });
                }
            }
            return list;
        }

        public void DeleteChiTietHoaDon(string maCTHD, string maHD, string maDT, int sl)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                new SqlCommand($"DELETE FROM ChiTietHoaDon WHERE MaCTHD='{maCTHD}'", conn).ExecuteNonQuery();
                new SqlCommand($"UPDATE HoaDon SET TongTien = (SELECT ISNULL(SUM(ThanhTien),0) FROM ChiTietHoaDon WHERE MaHD='{maHD}') WHERE MaHD='{maHD}'", conn).ExecuteNonQuery();
            }
        }

        // HÀM QUAN TRỌNG: CHECKOUT (Fix lỗi CS1061)
        public void Checkout(string maHD, string maKH)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string q = "UPDATE HoaDon SET TrangThai = N'DaThanhToan', NgayLap = GETDATE(), MaKH = @Ma WHERE MaHD = @HD";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@Ma", maKH);
                cmd.Parameters.AddWithValue("@HD", maHD);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // HÀM QUAN TRỌNG: LỊCH SỬ MUA HÀNG (Fix lỗi CS1061)
        public List<HoaDon> GetHoaDonsByMaKH(string maKH)
        {
            List<HoaDon> list = new List<HoaDon>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string q = "SELECT * FROM HoaDon WHERE MaKH = @Ma AND TrangThai = N'DaThanhToan' ORDER BY NgayLap DESC";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@Ma", maKH);
                conn.Open();
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new HoaDon
                    {
                        MaHD = r["MaHD"].ToString(),
                        NgayLap = Convert.ToDateTime(r["NgayLap"]),
                        TongTien = Convert.ToDecimal(r["TongTien"]),
                        TrangThai = r["TrangThai"].ToString()
                    });
                }
            }
            return list;
        }

        // HÀM QUAN TRỌNG: XUẤT HÓA ĐƠN (Fix lỗi CS1061)
        public DataSet GetHoaDonChiTietVaKhachHang(string maHD)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da1 = new SqlDataAdapter($"SELECT hd.*, kh.TenKH, kh.SDT, kh.DiaChi FROM HoaDon hd JOIN KhachHang kh ON hd.MaKH = kh.MaKH WHERE hd.MaHD='{maHD}'", conn);
                da1.Fill(ds, "HoaDon");
                SqlDataAdapter da2 = new SqlDataAdapter($"SELECT c.*, d.TenDT FROM ChiTietHoaDon c JOIN DienThoai d ON c.MaDT = d.MaDT WHERE c.MaHD='{maHD}'", conn);
                da2.Fill(ds, "ChiTiet");
            }
            return ds;
        }

        // --- 6. HOA DON ADMIN ---
        public List<HoaDon> GetHoaDons()
        {
            List<HoaDon> list = new List<HoaDon>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string q = @"SELECT hd.*, kh.TenKH, nv.TenNV FROM HoaDon hd 
                              LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH 
                              LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                              WHERE hd.TrangThai != N'TrongGioHang'";
                SqlCommand cmd = new SqlCommand(q, conn);
                try
                {
                    conn.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        list.Add(new HoaDon
                        {
                            MaHD = r["MaHD"].ToString(),
                            NgayLap = Convert.ToDateTime(r["NgayLap"]),
                            MaKH = r["MaKH"].ToString(),
                            TenKH = r["TenKH"] == DBNull.Value ? "" : r["TenKH"].ToString(),
                            MaNV = r["MaNV"] == DBNull.Value ? "" : r["MaNV"].ToString(),
                            TenNV = r["TenNV"] == DBNull.Value ? "" : r["TenNV"].ToString(),
                            TongTien = Convert.ToDecimal(r["TongTien"]),
                            TrangThai = r["TrangThai"].ToString()
                        });
                    }
                }
                catch (Exception ex) { throw new Exception("Lỗi lấy DS hóa đơn: " + ex.Message); }
            }
            return list;
        }

        public void UpdateHoaDonStatus(string maHD, string status)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string q = "UPDATE HoaDon SET TrangThai = @ST WHERE MaHD = @MaHD";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@ST", status);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteHoaDon(string maHD)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                new SqlCommand($"DELETE FROM ChiTietHoaDon WHERE MaHD='{maHD}'", conn).ExecuteNonQuery();
                new SqlCommand($"DELETE FROM HoaDon WHERE MaHD='{maHD}'", conn).ExecuteNonQuery();
            }
        }

        // --- 7. BAO CAO ---
        public List<BaoCaoLoiNhuan> GetBaoCaoTheoNgay(DateTime from, DateTime to)
        {
            List<BaoCaoLoiNhuan> list = new List<BaoCaoLoiNhuan>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string q = @"SELECT CONVERT(date, hd.NgayLap) as ThoiGian, SUM(hd.TongTien) as DoanhThu, 
                             SUM(ct.SoLuong * ct.GiaNhapLucBan) as ChiPhi 
                             FROM HoaDon hd JOIN ChiTietHoaDon ct ON hd.MaHD = ct.MaHD
                             WHERE hd.TrangThai = N'DaThanhToan' AND hd.NgayLap BETWEEN @F AND @T
                             GROUP BY CONVERT(date, hd.NgayLap)";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@F", from);
                cmd.Parameters.AddWithValue("@T", to);
                try
                {
                    conn.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        decimal dt = Convert.ToDecimal(r["DoanhThu"]);
                        decimal cp = r["ChiPhi"] == DBNull.Value ? 0 : Convert.ToDecimal(r["ChiPhi"]);
                        list.Add(new BaoCaoLoiNhuan { ThoiGian = Convert.ToDateTime(r["ThoiGian"]).ToString("dd/MM/yyyy"), DoanhThu = dt, ChiPhi = cp, LoiNhuan = dt - cp });
                    }
                }
                catch (Exception ex) { throw new Exception(ex.Message); }
            }
            return list;
        }

        public List<BaoCaoLoiNhuan> GetBaoCaoTheoThang(int nam)
        {
            List<BaoCaoLoiNhuan> list = new List<BaoCaoLoiNhuan>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string q = @"SELECT MONTH(hd.NgayLap) as ThoiGian, SUM(hd.TongTien) as DoanhThu, 
                             SUM(ct.SoLuong * ct.GiaNhapLucBan) as ChiPhi 
                             FROM HoaDon hd JOIN ChiTietHoaDon ct ON hd.MaHD = ct.MaHD
                             WHERE hd.TrangThai = N'DaThanhToan' AND YEAR(hd.NgayLap) = @Y
                             GROUP BY MONTH(hd.NgayLap)";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@Y", nam);
                try
                {
                    conn.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        decimal dt = Convert.ToDecimal(r["DoanhThu"]);
                        decimal cp = r["ChiPhi"] == DBNull.Value ? 0 : Convert.ToDecimal(r["ChiPhi"]);
                        list.Add(new BaoCaoLoiNhuan { ThoiGian = "Tháng " + r["ThoiGian"].ToString(), DoanhThu = dt, ChiPhi = cp, LoiNhuan = dt - cp });
                    }
                }
                catch (Exception ex) { throw new Exception(ex.Message); }
            }
            return list;
        }

        public List<BaoCaoLoiNhuan> GetBaoCaoTheoNam()
        {
            List<BaoCaoLoiNhuan> list = new List<BaoCaoLoiNhuan>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string q = @"SELECT YEAR(hd.NgayLap) as ThoiGian, SUM(hd.TongTien) as DoanhThu, 
                             SUM(ct.SoLuong * ct.GiaNhapLucBan) as ChiPhi 
                             FROM HoaDon hd JOIN ChiTietHoaDon ct ON hd.MaHD = ct.MaHD
                             WHERE hd.TrangThai = N'DaThanhToan'
                             GROUP BY YEAR(hd.NgayLap)";
                SqlCommand cmd = new SqlCommand(q, conn);
                try
                {
                    conn.Open();
                    SqlDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        decimal dt = Convert.ToDecimal(r["DoanhThu"]);
                        decimal cp = r["ChiPhi"] == DBNull.Value ? 0 : Convert.ToDecimal(r["ChiPhi"]);
                        list.Add(new BaoCaoLoiNhuan { ThoiGian = "Năm " + r["ThoiGian"].ToString(), DoanhThu = dt, ChiPhi = cp, LoiNhuan = dt - cp });
                    }
                }
                catch (Exception ex) { throw new Exception(ex.Message); }
            }
            return list;
        }
    }
}