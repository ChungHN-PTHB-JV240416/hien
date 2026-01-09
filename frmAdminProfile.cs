using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using QuanLyBanDienThoai.Models;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Utils;
using System.IO;
using System.Drawing.Drawing2D;

namespace QuanLyBanDienThoai.Forms.Admin
{
    public partial class frmAdminProfile : MaterialForm
    {
        // Khai báo sự kiện để Form cha (Dashboard) có thể lắng nghe
        public event Action ProfileUpdated;

        private DataAccess _dataAccess;
        private NhanVien _currentAdmin;
        private string _currentImagePath = null;

        // Controls
        private PictureBox picAvatar;
        private MaterialButton btnTaiAnhLen, btnLuuThongTin;
        // ĐÃ BỎ txtEmail VÀ txtDiaChi
        private MaterialTextBox2 txtMaNV, txtTenNV, txtSDT, txtChucVu;

        public frmAdminProfile()
        {
            _dataAccess = new DataAccess();
            _currentAdmin = SessionManager.CurrentAdmin;
            InitializeComponent();
            InitializeLayout();
            this.Text = $"Thông tin cá nhân Admin: {_currentAdmin?.TenNV}";
            LoadAdminProfile();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmAdminProfile
            // 
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.MaximizeBox = false;
            this.Name = "frmAdminProfile";
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAdminProfile_Load);
            this.ResumeLayout(false);

        }

        private void InitializeLayout()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Padding = new Padding(20);

            var tblMain = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(0) };
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200)); // Ảnh
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));  // Input Fields
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); // Tiêu đề
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 200)); // Ảnh và nút Tải (TĂNG KHÔNG GIAN)
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Input

            this.Controls.Add(tblMain);

            // --- 1. Tiêu đề ---
            var lblTitle = CreateMaterialLabel("CẬP NHẬT THÔNG TIN CÁ NHÂN", true);
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 121, 107);
            tblMain.Controls.Add(lblTitle, 0, 0);
            tblMain.SetColumnSpan(lblTitle, 2);

            // --- 2. KHU VỰC ẢNH VÀ TẢI (Cột 0, Hàng 1) ---
            var pnlAvatarSection = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            pnlAvatarSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 150)); // Ảnh
            pnlAvatarSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); // Nút Tải ảnh
            tblMain.Controls.Add(pnlAvatarSection, 0, 1);

            picAvatar = new PictureBox
            {
                Size = new Size(150, 150),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                Margin = new Padding(25, 0, 0, 0)
            };
            picAvatar.Paint += (s, e) => RoundPictureBox(e.Graphics, picAvatar.Width, picAvatar.Height);
            pnlAvatarSection.Controls.Add(picAvatar, 0, 0);

            // ĐÃ SỬA: SỬ DỤNG HÀM TIỆN ÍCH MỚI (Lưu ý: MaterialButtonType.Contained không có Primary)
            btnTaiAnhLen = CreateActionButton("Tải ảnh lên", Color.Gray, 150, MaterialButton.MaterialButtonType.Contained);
            btnTaiAnhLen.Click += BtnTaiAnhLen_Click;
            btnTaiAnhLen.Margin = new Padding(25, 5, 0, 0); // Đẩy nút ngang hàng với ảnh
            pnlAvatarSection.Controls.Add(btnTaiAnhLen, 0, 1);


            // --- 3. KHU VỰC INPUT (Cột 1, Hàng 1 & 2) ---
            var tblInputs = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 2 };
            tblInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            tblInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            tblInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            tblInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); // Hàng nút

            // Textboxes
            txtMaNV = CreateTextBox2("Mã nhân viên", true);
            txtChucVu = CreateTextBox2("Chức vụ", true);
            txtTenNV = CreateTextBox2("Họ và Tên", false);
            txtSDT = CreateTextBox2("Số điện thoại", false);

            // Layout
            tblInputs.Controls.Add(txtMaNV, 0, 0);
            tblInputs.Controls.Add(txtChucVu, 1, 0);
            tblInputs.Controls.Add(txtTenNV, 0, 1);
            tblInputs.Controls.Add(txtSDT, 1, 1);

            // Nút LƯU THÔNG TIN (Hàng 3, Cột 0 - ĐÃ FIX LỆCH)
            btnLuuThongTin = CreateActionButton("LƯU THÔNG TIN", Color.FromArgb(0, 150, 136), 200, MaterialButton.MaterialButtonType.Contained);
            btnLuuThongTin.Click += BtnLuuThongTin_Click;
            btnLuuThongTin.Margin = new Padding(5);

            // Dùng FlowLayoutPanel để căn chỉnh nút Lưu ngang hàng với các ô input
            var flowSaveButton = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            flowSaveButton.Controls.Add(btnLuuThongTin);

            tblInputs.Controls.Add(flowSaveButton, 0, 3);
            tblMain.Controls.Add(tblInputs, 1, 1);
            tblMain.SetRowSpan(tblInputs, 2);
        }

        private void RoundPictureBox(Graphics g, int w, int h)
        {
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, w - 1, h - 1);
                picAvatar.Region = new Region(gp);
            }
        }

        // --- LOAD DATA ---
        private void LoadAdminProfile()
        {
            if (_currentAdmin == null) return;

            txtMaNV.Text = _currentAdmin.MaNV;
            txtTenNV.Text = _currentAdmin.TenNV;
            txtSDT.Text = _currentAdmin.SDT;
            txtChucVu.Text = _currentAdmin.ChucVu;

            LoadAvatar(_currentAdmin.AnhDaiDienURL);
        }

        private void LoadAvatar(string hinhAnhURL)
        {
            if (string.IsNullOrEmpty(hinhAnhURL) || !File.Exists(hinhAnhURL))
            {
                picAvatar.Image = null;
                return;
            }
            try
            {
                // Đọc file ảnh bằng MemoryStream để tránh khóa file
                using (var stream = new MemoryStream(File.ReadAllBytes(hinhAnhURL)))
                {
                    picAvatar.Image = Image.FromStream(stream);
                }
                _currentImagePath = hinhAnhURL;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading avatar: " + ex.Message);
                picAvatar.Image = null;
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
                            picAvatar.Image = (Image)Image.FromStream(stream).Clone();
                        }
                        _currentImagePath = ofd.FileName; // Lưu đường dẫn tạm
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi tải ảnh: " + ex.Message, "Lỗi File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void frmAdminProfile_Load(object sender, EventArgs e)
        {

        }

        private void BtnLuuThongTin_Click(object sender, EventArgs e)
        {
            string hinhAnhURL = _currentAdmin.AnhDaiDienURL;

            if (string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Tên không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Xử lý ảnh mới nếu có
            if (_currentImagePath != null && !(_currentImagePath == _currentAdmin.AnhDaiDienURL))
            {
                try
                {
                    string folderPath = Path.Combine(Application.StartupPath, "Images", "AdminAvatars");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    string fileExtension = Path.GetExtension(_currentImagePath);
                    string newFileName = $"{_currentAdmin.MaNV}_{DateTime.Now.Ticks}{fileExtension}";
                    string fullDestPath = Path.Combine(folderPath, newFileName);

                    // Đảm bảo Form Profile không khóa file ảnh nguồn khi sao chép
                    using (var sourceStream = new FileStream(_currentImagePath, FileMode.Open, FileAccess.Read))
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

            // 2. Cập nhật thông tin NhanVien
            NhanVien updatedAdmin = new NhanVien
            {
                MaNV = _currentAdmin.MaNV,
                TenNV = txtTenNV.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                ChucVu = txtChucVu.Text.Trim(),
                AnhDaiDienURL = hinhAnhURL
            };

            try
            {
                _dataAccess.UpdateNhanVien(updatedAdmin);

                // 3. Cập nhật Session
                SessionManager.LoginAsAdmin(updatedAdmin, SessionManager.Role);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. THÔNG BÁO CHO FORM DASHBOARD ĐỂ TẢI LẠI DỮ LIỆU
                ProfileUpdated?.Invoke();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật DB: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private MaterialTextBox2 CreateTextBox2(string hint, bool readOnly)
        {
            return new MaterialTextBox2 { Hint = hint, ReadOnly = readOnly, Dock = DockStyle.Fill, Height = 48, Margin = new Padding(5) };
        }

        // ĐÃ SỬA LỖI CS0117: Chuyển sang nhận màu Color và Type
        private MaterialButton CreateActionButton(string text, Color backColor, int width, MaterialButton.MaterialButtonType type)
        {
            var btn = new MaterialButton
            {
                Text = text,
                Width = width,
                Height = 40,
                Margin = new Padding(5),
                Type = type,
                // Đặt BackColor thủ công
                BackColor = backColor
            };
            return btn;
        }
    }
}