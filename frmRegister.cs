using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Models;
using QuanLyBanDienThoai.Utils; // Thêm Utils

namespace QuanLyBanDienThoai.Forms
{
    public class frmRegister : MaterialForm
    {
        private MaterialTextBox2 txtTenKH, txtEmail, txtMatKhau, txtXacNhanMatKhau;
        private MaterialButton btnDangKy, btnHuy;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Name = "frmRegister";
            this.Load += new System.EventHandler(this.frmRegister_Load);
            this.ResumeLayout(false);

        }

        private void frmRegister_Load(object sender, EventArgs e)
        {

        }

        private DataAccess dataAccess;

        public frmRegister()
        {
            dataAccess = new DataAccess();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Green600, Primary.Green700,
                Primary.Green100, Accent.Red200,
                TextShade.WHITE
            );

            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Đăng ký tài khoản khách hàng";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.Sizable = false;

            var lblTitle = new MaterialLabel
            {
                Text = "TẠO TÀI KHOẢN MỚI",
                FontType = MaterialSkinManager.fontType.H4,
                HighEmphasis = true,
                Location = new Point(0, 80),
                Size = new Size(this.ClientSize.Width, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            int leftMargin = 50;
            int controlWidth = this.ClientSize.Width - (leftMargin * 2);

            // --- Tên Khách Hàng ---
            txtTenKH = new MaterialTextBox2
            {
                Hint = "Họ và Tên",
                Width = controlWidth,
                Location = new Point(leftMargin, 150)
            };
            this.Controls.Add(txtTenKH);

            // --- Email (Tên đăng nhập) ---
            txtEmail = new MaterialTextBox2
            {
                Hint = "Email (dùng để đăng nhập)",
                Width = controlWidth,
                Location = new Point(leftMargin, txtTenKH.Bottom + 15)
            };
            this.Controls.Add(txtEmail);

            // --- Mật khẩu ---
            txtMatKhau = new MaterialTextBox2
            {
                Hint = "Mật khẩu",
                UseSystemPasswordChar = true,
                Width = controlWidth,
                Location = new Point(leftMargin, txtEmail.Bottom + 15)
            };
            this.Controls.Add(txtMatKhau);

            // --- Xác nhận Mật khẩu ---
            txtXacNhanMatKhau = new MaterialTextBox2
            {
                Hint = "Xác nhận mật khẩu",
                UseSystemPasswordChar = true,
                Width = controlWidth,
                Location = new Point(leftMargin, txtMatKhau.Bottom + 15)
            };
            this.Controls.Add(txtXacNhanMatKhau);

            // --- Nút Đăng ký ---
            btnDangKy = new MaterialButton
            {
                Text = "Đăng Ký",
                Type = MaterialButton.MaterialButtonType.Contained,
                HighEmphasis = true,
                Size = new Size(controlWidth, 40),
                Location = new Point(leftMargin, txtXacNhanMatKhau.Bottom + 30)
            };
            btnDangKy.Click += btnDangKy_Click;
            this.Controls.Add(btnDangKy);

            // --- Nút Hủy ---
            btnHuy = new MaterialButton
            {
                Text = "Hủy bỏ",
                Type = MaterialButton.MaterialButtonType.Outlined,
                Size = new Size(controlWidth, 40),
                Location = new Point(leftMargin, btnDangKy.Bottom + 10)
            };
            btnHuy.Click += (s, e) => this.Close(); // Chỉ cần đóng form
            this.Controls.Add(btnHuy);

            this.AcceptButton = btnDangKy;
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string tenKH = txtTenKH.Text.Trim();
            string email = txtEmail.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string xacNhan = txtXacNhanMatKhau.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenKH) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
            {
                MaterialMessageBox.Show(this, "Vui lòng điền đầy đủ Tên, Email và Mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhau != xacNhan)
            {
                MaterialMessageBox.Show(this, "Mật khẩu và Xác nhận mật khẩu không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MaterialMessageBox.Show(this, "Định dạng Email không hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (dataAccess.CheckEmailExists(email))
                {
                    MaterialMessageBox.Show(this, "Email này đã được sử dụng. Vui lòng chọn Email khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                KhachHang kh = new KhachHang
                {
                    TenKH = tenKH,
                    Email = email,
                    MatKhau = matKhau
                };

                dataAccess.RegisterUser(kh);

                // GỬI EMAIL CHÀO MỪNG (LOGIC MỚI)
                EmailService.SendWelcomeEmail(email, tenKH);

                MaterialMessageBox.Show(this, "Đăng ký thành công! Email chào mừng đã được gửi.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Đóng form Đăng ký
            }
            catch (Exception ex)
            {
                MaterialMessageBox.Show(this, $"Lỗi khi đăng ký: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}