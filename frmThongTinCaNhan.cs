using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Models;
using QuanLyBanDienThoai.Utils;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using MaterialSkin.Controls;
using System.Drawing.Drawing2D;

namespace QuanLyBanDienThoai.Forms
{
    public class frmThongTinCaNhan : MaterialForm
    {
        // Controls
        private MaterialTabControl tabControl;
        private TabPage tabPageInfo;
        private TabPage tabPagePassword;

        // Tab Info Controls
        private PictureBox picUserAvatar;
        private MaterialButton btnTaiAnhLen; // NÚT TẢI ẢNH ĐẠI DIỆN
        private MaterialTextBox2 txtMaKH, txtEmail, txtTenKH, txtSDT;
        private MaterialMultiLineTextBox2 txtDiaChi;
        private MaterialButton btnLuuThongTin;

        // Tab Password Controls
        private MaterialTextBox2 txtMatKhauCu, txtMatKhauMoi, txtXacNhanMatKhau;
        private MaterialButton btnDoiMatKhau;

        // Data & State
        private DataAccess dataAccess;
        private KhachHang currentUser;
        private string currentImagePath = null; // Đường dẫn tạm thời của ảnh mới được chọn

        public frmThongTinCaNhan()
        {
            dataAccess = new DataAccess();
            currentUser = SessionManager.CurrentUser; // Lấy user đang đăng nhập
            InitializeComponent();
            InitializeLayout(); // Tên hàm đã được đặt lại là InitializeLayout
            LoadUserProfile();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // TĂNG KÍCH THƯỚC FORM
            this.ClientSize = new System.Drawing.Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Sizable = false;
            this.ResumeLayout(false);
        }

        // Tên hàm đã được đặt lại là InitializeLayout
        private void InitializeLayout()
        {
            this.Text = "Thông tin cá nhân";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Sizable = false;

            this.BackColor = Color.White;

            // --- Tab Control ---
            tabControl = new MaterialTabControl
            {
                Dock = DockStyle.Fill,
            };
            this.Controls.Add(tabControl);

            tabPageInfo = new TabPage("Thông tin chung");
            tabPagePassword = new TabPage("Đổi mật khẩu");

            tabControl.TabPages.Add(tabPageInfo);
            tabControl.TabPages.Add(tabPagePassword);

            // --- Thiết kế Tab 1: Thông tin chung ---
            InitializeInfoTab();

            // --- Thiết kế Tab 2: Đổi mật khẩu ---
            InitializePasswordTab();
        }

        private void InitializeInfoTab()
        {
            tabPageInfo.BackColor = Color.White;

            // Bố cục chung cho Tab Info
            var tblLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, Padding = new Padding(20) }; // Tăng Padding
            tblLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180)); // Avatar Column
            tblLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));  // Input Column

            // Tăng chiều cao hàng để chứa MultiLineTextBox
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 160)); // Avatar
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));  // Nút Tải ảnh
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // Mã KH
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // Email
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // Tên
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // SĐT
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));  // Địa chỉ (Tăng lên 90px để không cắt)
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Nút Lưu

            // 1. Avatar (0,0)
            picUserAvatar = new PictureBox
            {
                Dock = DockStyle.Fill,
                Size = new Size(150, 150),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle
            };
            picUserAvatar.Paint += (s, e) => RoundPictureBox(e.Graphics, picUserAvatar.Width, picUserAvatar.Height);
            tblLayout.Controls.Add(picUserAvatar, 0, 0);

            // 2. Tải ảnh (0,1)
            btnTaiAnhLen = CreateActionButton("Tải ảnh mới", Primary.Grey500, 150);
            btnTaiAnhLen.Click += BtnTaiAnhLen_Click;
            tblLayout.Controls.Add(btnTaiAnhLen, 0, 1);

            // 3. Inputs (Cột 1)
            txtMaKH = CreateTextBox2("Mã khách hàng", true);
            txtEmail = CreateTextBox2("Email (Không thể sửa)", true);
            txtTenKH = CreateTextBox2("Họ và Tên", false);
            txtSDT = CreateTextBox2("Số điện thoại", false);
            // Height MultiLineTextBox đã được tăng để hiển thị rõ ràng
            txtDiaChi = CreateMultiLineTextBox2("Địa chỉ", false, 60);

            tblLayout.Controls.Add(txtMaKH, 1, 0);
            tblLayout.Controls.Add(txtEmail, 1, 1);
            tblLayout.Controls.Add(txtTenKH, 1, 2);
            tblLayout.Controls.Add(txtSDT, 1, 3);
            tblLayout.Controls.Add(txtDiaChi, 1, 4);

            // 4. Nút Lưu (Cột 1, Hàng 5)
            btnLuuThongTin = CreateActionButton("Lưu Thay Đổi", Primary.Teal500, 200);
            btnLuuThongTin.Click += BtnLuuThongTin_Click;
            tblLayout.Controls.Add(btnLuuThongTin, 1, 5);

            tabPageInfo.Controls.Add(tblLayout);
        }

        private void InitializePasswordTab()
        {
            tabPagePassword.BackColor = Color.White;

            var tblLayout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            tblLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));


            txtMatKhauCu = CreateTextBox2("Mật khẩu cũ", false, true, 48);
            txtMatKhauMoi = CreateTextBox2("Mật khẩu mới", false, true, 48);
            txtXacNhanMatKhau = CreateTextBox2("Xác nhận mật khẩu mới", false, true, 48);

            btnDoiMatKhau = CreateActionButton("Đổi Mật Khẩu", Primary.Teal500, 200);
            btnDoiMatKhau.Click += BtnDoiMatKhau_Click;

            tblLayout.Controls.Add(txtMatKhauCu, 0, 0);
            tblLayout.Controls.Add(txtMatKhauMoi, 0, 1);
            tblLayout.Controls.Add(txtXacNhanMatKhau, 0, 2);
            tblLayout.Controls.Add(btnDoiMatKhau, 0, 4);

            tabPagePassword.Controls.Add(tblLayout);
        }

        private void RoundPictureBox(Graphics g, int w, int h)
        {
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, w - 1, h - 1);
                picUserAvatar.Region = new Region(gp);
            }
        }

        // --- LOAD DATA ---
        private void LoadUserProfile()
        {
            if (currentUser == null) return;

            txtMaKH.Text = currentUser.MaKH;
            txtEmail.Text = currentUser.Email;
            txtTenKH.Text = currentUser.TenKH;
            txtSDT.Text = currentUser.SDT;
            txtDiaChi.Text = currentUser.DiaChi; // Tải địa chỉ

            LoadAvatar(currentUser.AnhDaiDienURL);
        }

        private void LoadAvatar(string hinhAnhURL)
        {
            if (string.IsNullOrEmpty(hinhAnhURL) || !File.Exists(hinhAnhURL))
            {
                picUserAvatar.Image = null;
                return;
            }
            try
            {
                // Đọc file ảnh bằng MemoryStream để tránh khóa file
                using (var stream = new MemoryStream(File.ReadAllBytes(hinhAnhURL)))
                {
                    picUserAvatar.Image = Image.FromStream(stream);
                }
                currentImagePath = hinhAnhURL;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading avatar: " + ex.Message);
                picUserAvatar.Image = null;
            }
        }

        // --- EVENT HANDLERS ---
        private void BtnTaiAnhLen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";
                ofd.Title = "Chọn ảnh đại diện";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Clone ảnh để không khóa file
                        using (var stream = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                        {
                            picUserAvatar.Image = (Image)Image.FromStream(stream).Clone();
                        }
                        currentImagePath = ofd.FileName; // Lưu đường dẫn tạm
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi tải ảnh: " + ex.Message, "Lỗi File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnLuuThongTin_Click(object sender, EventArgs e)
        {
            string hinhAnhURL = currentUser.AnhDaiDienURL;

            if (string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                MessageBox.Show("Tên không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Xử lý ảnh mới nếu có
            if (currentImagePath != null && !(currentImagePath == currentUser.AnhDaiDienURL))
            {
                try
                {
                    string folderPath = Path.Combine(Application.StartupPath, "Images", "Avatars");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    string fileExtension = Path.GetExtension(currentImagePath);
                    string newFileName = $"{currentUser.MaKH}_{DateTime.Now.Ticks}{fileExtension}";
                    string fullDestPath = Path.Combine(folderPath, newFileName);

                    // Đảm bảo Form Profile không khóa file ảnh nguồn khi sao chép
                    using (var sourceStream = new FileStream(currentImagePath, FileMode.Open, FileAccess.Read))
                    {
                        using (var destStream = new FileStream(fullDestPath, FileMode.Create, FileAccess.Write))
                        {
                            sourceStream.CopyTo(destStream);
                        }
                    }

                    hinhAnhURL = fullDestPath; // Cập nhật đường dẫn mới
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu ảnh: " + ex.Message, "Lỗi File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // 2. Cập nhật thông tin KhachHang
            KhachHang updatedUser = new KhachHang
            {
                MaKH = currentUser.MaKH,
                Email = currentUser.Email, // Email không đổi
                MatKhau = currentUser.MatKhau, // Mật khẩu không đổi
                TenKH = txtTenKH.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                AnhDaiDienURL = hinhAnhURL
            };

            try
            {
                dataAccess.UpdateKhachHang(updatedUser);

                // 3. Cập nhật lại Session
                SessionManager.UpdateCurrentUser(updatedUser);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string mkCu = txtMatKhauCu.Text;
            string mkMoi = txtMatKhauMoi.Text;
            string xacNhan = txtXacNhanMatKhau.Text;

            if (string.IsNullOrWhiteSpace(mkCu) || string.IsNullOrWhiteSpace(mkMoi) || string.IsNullOrWhiteSpace(xacNhan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 3 trường mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mkMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string tenDangNhap = SessionManager.CurrentUser.Email;

                // 1. Kiểm tra mật khẩu cũ
                if (!dataAccess.KiemTraMatKhauCu(tenDangNhap, mkCu))
                {
                    MessageBox.Show("Mật khẩu cũ không chính xác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Đổi mật khẩu mới
                dataAccess.DoiMatKhau(tenDangNhap, mkMoi);

                // Cập nhật lại mật khẩu trong Session (rất quan trọng)
                currentUser.MatKhau = mkMoi;
                SessionManager.UpdateCurrentUser(currentUser);

                MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset fields
                txtMatKhauCu.Text = "";
                txtMatKhauMoi.Text = "";
                txtXacNhanMatKhau.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đổi mật khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- UTILITY CONTROLS ---

        private MaterialLabel CreateMaterialLabel(string text, bool bold)
        {
            return new MaterialLabel
            {
                Text = text,
                Font = new Font("Segoe UI", 12F, bold ? FontStyle.Bold : FontStyle.Regular),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(5)
            };
        }

        private MaterialTextBox2 CreateTextBox2(string hint, bool readOnly, bool isPassword = false, int height = 48)
        {
            return new MaterialTextBox2
            {
                Hint = hint,
                ReadOnly = readOnly,
                Dock = DockStyle.Fill,
                Height = height,
                Margin = new Padding(5),
                UseSystemPasswordChar = isPassword
            };
        }

        private MaterialMultiLineTextBox2 CreateMultiLineTextBox2(string hint, bool readOnly, int height = 48)
        {
            return new MaterialMultiLineTextBox2 { Hint = hint, ReadOnly = readOnly, Dock = DockStyle.Fill, Height = height, Margin = new Padding(5) };
        }

        private MaterialButton CreateActionButton(string text, Primary primaryColor, int width)
        {
            var btn = new MaterialButton { Text = text, Width = width, Height = 40, Margin = new Padding(5), Type = MaterialButton.MaterialButtonType.Contained };
            return btn;
        }

        private void frmThongTinCaNhan_Load(object sender, EventArgs e) { }
    }
}