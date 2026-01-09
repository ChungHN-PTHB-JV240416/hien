using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Models;
using QuanLyBanDienThoai.Utils;
using MaterialSkin.Controls;
using MaterialSkin;
using QuanLyBanDienThoai.Forms.Admin;

namespace QuanLyBanDienThoai.Forms
{
    public class frmLogin : MaterialForm
    {
        private MaterialTextBox2 txtUser, txtPass;
        private MaterialButton btnLogin, btnRegister;
        private DataAccess db;
        private MaterialCheckbox chkShowPass;

        public frmLogin() { db = new DataAccess(); InitializeComponent(); }

        private void InitializeComponent()
        {
            this.Text = "Đăng Nhập"; this.Size = new Size(450, 550); this.StartPosition = FormStartPosition.CenterScreen;

            var lblTitle = new MaterialLabel { Text = "ĐĂNG NHẬP HỆ THỐNG", FontType = MaterialSkinManager.fontType.H5, Location = new Point(0, 80), Size = new Size(450, 40), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblTitle);

            txtUser = new MaterialTextBox2 { Hint = "Tên đăng nhập / Email", Location = new Point(50, 140), Width = 350, Text = "admin" };
            txtPass = new MaterialTextBox2 { Hint = "Mật khẩu", Location = new Point(50, 200), Width = 350, UseSystemPasswordChar = true, Text = "admin123" };

            chkShowPass = new MaterialCheckbox { Text = "Hiện mật khẩu", Location = new Point(50, 260) };
            chkShowPass.CheckedChanged += (s, e) => txtPass.UseSystemPasswordChar = !chkShowPass.Checked;

            btnLogin = new MaterialButton { Text = "ĐĂNG NHẬP", Location = new Point(50, 310), Width = 350, Height = 45 };
            btnLogin.Click += (s, e) => Login();

            btnRegister = new MaterialButton { Text = "ĐĂNG KÝ TÀI KHOẢN", Location = new Point(50, 370), Width = 350, Type = MaterialButton.MaterialButtonType.Outlined };

            // --- ĐÃ SỬA: Kích hoạt sự kiện click để mở form đăng ký ---
            btnRegister.Click += (s, e) => OpenRegisterForm();

            this.Controls.AddRange(new Control[] { txtUser, txtPass, chkShowPass, btnLogin, btnRegister });
        }

        // Hàm mở form đăng ký
        private void OpenRegisterForm()
        {
            try
            {
                frmRegister frm = new frmRegister();
                frm.ShowDialog(this); // Hiển thị form đăng ký
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở form đăng ký: " + ex.Message);
            }
        }

        private void Login()
        {
            string u = txtUser.Text.Trim();
            string p = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p)) { MessageBox.Show("Vui lòng nhập đủ thông tin."); return; }

            try
            {
                // 1. Admin Login
                var adminAccount = db.LoginAdmin(u, p);
                if (adminAccount != null)
                {
                    // Lấy thông tin nhân viên đầy đủ (bao gồm ẢNH)
                    var nhanVienFull = db.GetNhanVienByMaNV(adminAccount.MaNV);
                    if (nhanVienFull != null)
                    {
                        SessionManager.LoginAsAdmin(nhanVienFull, adminAccount.Quyen);
                        new frmAdminDashboard().Show();
                        this.Hide();
                        return;
                    }
                }

                // 2. User Login
                var user = db.LoginUser(u, p);
                if (user != null)
                {
                    if (user.TrangThai == "Locked") { MessageBox.Show("Tài khoản đã bị khóa."); return; }
                    SessionManager.LoginAsUser(user);
                    new frmCuaHang().Show();
                    this.Hide();
                    return;
                }

                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}