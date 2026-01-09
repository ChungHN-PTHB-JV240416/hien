using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using QuanLyBanDienThoai.Forms.Admin;
using QuanLyBanDienThoai.Utils;
using System.Reflection;
using System.IO; // Cần cho File.Exists

namespace QuanLyBanDienThoai.Forms
{
    public partial class frmAdminDashboard : MaterialForm
    {
        private Panel pnlTopBar;
        private Panel pnlSidebar;
        private Panel pnlMainContent;
        private TableLayoutPanel tblMenu;

        private PictureBox picAvatar; // Dùng để hiển thị ảnh đại diện
        private Label lblUserName;
        private MaterialButton btnLogout;

        // Đổi active button sang kiểu Button cơ bản
        private Button activeButton = null;

        public frmAdminDashboard()
        {
            InitializeComponent();
            InitializeMaterialSkin();
            InitializeLayout();

            this.Text = "Hệ thống Quản lý Bán Điện Thoại - Admin";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1100, 700);

            LoadUserInfo();
        }

        private void InitializeMaterialSkin()
        {
            var skin = MaterialSkinManager.Instance;
            skin.AddFormToManage(this);
            skin.Theme = MaterialSkinManager.Themes.LIGHT;

            // Bảng màu: Teal + Amber
            skin.ColorScheme = new ColorScheme(
                Primary.Teal500, Primary.Teal700, Primary.Teal100,
                Accent.Amber400,
                TextShade.WHITE
            );
        }

        private void InitializeLayout()
        {
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;

            // ==================== 1. TOPBAR (Header) ====================
            pnlTopBar = new Panel
            {
                Height = 70,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(25, 0, 25, 0)
            };
            this.Controls.Add(pnlTopBar);

            var lblTitle = new Label
            {
                Text = "QUẢN LÝ BÁN ĐIỆN THOẠI",
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top,
                Location = new Point(20, (pnlTopBar.Height - 30) / 2)
            };
            pnlTopBar.Controls.Add(lblTitle);

            // === Avatar + Tên + Đăng xuất (góc phải) ===
            var tblUser = new TableLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 350,
                Height = 70,
                ColumnCount = 3,
                Padding = new Padding(0, 10, 20, 10),
                BackColor = Color.Transparent
            };
            tblUser.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));
            tblUser.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tblUser.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));

            picAvatar = new PictureBox
            {
                Size = new Size(48, 48),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(0, 121, 107), // Teal 700
                Cursor = Cursors.Hand,
                Margin = new Padding(0)
            };
            picAvatar.Paint += (s, e) => RoundPictureBox(e.Graphics, picAvatar.Width, picAvatar.Height);

            lblUserName = new Label
            {
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(12, 0, 10, 0)
            };

            btnLogout = new MaterialButton
            {
                Text = "ĐĂNG XUẤT",
                Width = 110,
                Height = 38,
                UseAccentColor = true,
                Type = MaterialButton.MaterialButtonType.Contained,
                Anchor = AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom
            };
            btnLogout.Click += (s, e) => DangXuat();

            tblUser.Controls.Add(picAvatar, 0, 0);
            tblUser.Controls.Add(lblUserName, 1, 0);
            tblUser.Controls.Add(btnLogout, 2, 0);
            pnlTopBar.Controls.Add(tblUser);

            // Gắn sự kiện Click vào avatar để mở Profile
            picAvatar.Click += (s, e) => OpenAdminProfileForm();

            lblTitle.BringToFront();

            // ==================== 2. SIDEBAR (Menu) ====================
            pnlSidebar = new Panel
            {
                Width = 220,
                Dock = DockStyle.Left,
                // MÀU NỀN SIDEBAR: Teal 700 
                BackColor = Color.FromArgb(0, 121, 107)
            };
            this.Controls.Add(pnlSidebar);

            tblMenu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                // Tăng RowCount lên 9 để chứa nút Profile
                RowCount = 9,
                Padding = new Padding(10, 15, 10, 15),
                BackColor = Color.Transparent
            };
            tblMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            // Tạo đủ hàng cho các mục menu + nút Profile
            for (int i = 0; i < 7; i++)
                tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Hàng giữ chỗ màu nền

            pnlSidebar.Controls.Add(tblMenu);

            CreateMenuItems();

            // ==================== 3. MAIN CONTENT (Panel giữ chỗ) ====================
            pnlMainContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20),
                AutoScroll = true
            };
            this.Controls.Add(pnlMainContent);

            var lblWelcome = new Label
            {
                Text = "Chào mừng Admin! Chọn chức năng ở Menu bên trái.",
                Font = new Font("Segoe UI", 16F, FontStyle.Italic),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlMainContent.Controls.Add(lblWelcome);

            pnlTopBar.BringToFront();
            pnlSidebar.BringToFront();
        }

        private void RoundPictureBox(Graphics g, int w, int h)
        {
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, w - 1, h - 1);
                picAvatar.Region = new Region(gp);
            }
        }

        private void CreateMenuItems()
        {
            var menuItems = new[]
            {
                new { Text = "QUẢN LÝ HÃNG SẢN XUẤT", FormType = typeof(frmHangSanXuat), Index = 0 },
                new { Text = "QUẢN LÝ ĐIỆN THOẠI", FormType = typeof(frmDienThoai), Index = 1 },
                new { Text = "QUẢN LÝ NHÂN VIÊN", FormType = typeof(frmNhanVien), Index = 2 },
                new { Text = "QUẢN LÝ HÓA ĐƠN", FormType = typeof(frmHoaDon), Index = 3 },
                new { Text = "THỐNG KÊ BÁO CÁO", FormType = typeof(frmThongKe), Index = 4 },
                new { Text = "QUẢN LÝ TÀI KHOẢN (USER)", FormType = typeof(frmQuanLyTaiKhoan), Index = 5 },
                new { Text = "THÔNG TIN CÁ NHÂN", FormType = typeof(frmAdminProfile), Index = 6 }
            };

            for (int i = 0; i < menuItems.Length; i++)
            {
                var item = menuItems[i];
                // Dùng Button cơ bản của Windows Forms
                var btn = CreateFullWidthButton(item.Text);
                btn.Tag = item.FormType;

                btn.Click += (s, e) =>
                {
                    SetActiveButton((Button)btn);
                    OpenChildForm(item.FormType);
                };

                tblMenu.Controls.Add(btn, 0, item.Index);

                // KHÔNG CÓ ACTIVE MẶC ĐỊNH
            }
        }

        // ĐÃ SỬA: Chuyển sang sử dụng System.Windows.Forms.Button cơ bản
        private Button CreateFullWidthButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Height = 45,
                Margin = new Padding(0, 2, 0, 2),

                // MÀU SẮC CHỦ ĐẠO
                BackColor = Color.FromArgb(0, 121, 107),
                ForeColor = Color.WhiteSmoke, // CHỮ TRẮNG (NON-ACTIVE)

                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),

                // THIẾT LẬP STYLE
                FlatStyle = FlatStyle.Flat,
                FlatAppearance =
                {
                    BorderSize = 0,
                    MouseOverBackColor = Color.FromArgb(0, 150, 136), // Teal sáng hơn khi hover
                    MouseDownBackColor = Color.FromArgb(0, 170, 156) // Teal đậm hơn khi click
                },
                Cursor = Cursors.Hand
            };

            return btn;
        }

        // ĐÃ SỬA: Chuyển sang sử dụng System.Windows.Forms.Button cơ bản
        private void SetActiveButton(Button btn)
        {
            // Reset nút cũ
            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(0, 121, 107); // Teal 700 (NON-ACTIVE)
                activeButton.ForeColor = Color.WhiteSmoke; // Màu trắng khi không active
                activeButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }

            activeButton = btn;
            // Màu nhấn: Amber (Màu hổ phách)
            btn.BackColor = Color.FromArgb(255, 193, 7);
            btn.ForeColor = Color.Black; // Chữ đen trên nền vàng Active
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void OpenChildForm(Type childFormType)
        {
            if (!typeof(Form).IsAssignableFrom(childFormType)) return;

            try
            {

                Form newForm = (Form)Activator.CreateInstance(childFormType);

                // Nếu là form Admin Profile, chúng ta cần đăng ký sự kiện làm mới
                if (newForm is frmAdminProfile profileForm)
                {
                    profileForm.ProfileUpdated += RefreshAdminInfo; // Đăng ký sự kiện
                }

                newForm.StartPosition = FormStartPosition.CenterScreen;
                newForm.WindowState = FormWindowState.Maximized;

                this.Hide();

                newForm.FormClosed += (s, args) =>
                {
                    this.Show();
                    ((Form)s).Dispose();
                };

                newForm.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở Form {childFormType.Name}. Lỗi: {ex.Message}", "Lỗi Khởi Tạo Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // HÀM MỚI ĐỂ MỞ FORM ADMIN PROFILE TỪ AVATAR
        private void OpenAdminProfileForm()
        {
            // Kiểm tra session trước
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUserType != SessionManager.UserType.Admin) return;

            try
            {
                frmAdminProfile profileForm = new frmAdminProfile();
                profileForm.ProfileUpdated += RefreshAdminInfo; // Đăng ký sự kiện

                profileForm.ShowDialog(this);
                // Sau khi form đóng, ta gọi Refresh Admin Info để cập nhật ảnh
                RefreshAdminInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở hồ sơ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // HÀM MỚI ĐỊNH NGHĨA ĐỂ LÀM MỚI THÔNG TIN (FIX LỖI CS0103)
        public void RefreshAdminInfo()
        {
            // Lấy thông tin mới nhất từ Session
            var admin = SessionManager.CurrentAdmin;

            // 1. Cập nhật tên
            lblUserName.Text = admin?.TenNV ?? "Admin";

            // 2. Cập nhật ảnh đại diện
            if (admin != null && !string.IsNullOrEmpty(admin.AnhDaiDienURL) && File.Exists(admin.AnhDaiDienURL))
            {
                try
                {
                    // Sử dụng cách đọc không khóa file
                    using (var stream = new MemoryStream(File.ReadAllBytes(admin.AnhDaiDienURL)))
                    {
                        picAvatar.Image = Image.FromStream(stream);
                    }
                }
                catch
                {
                    picAvatar.Image = null; // Gán null nếu lỗi file
                }
            }
            else
            {
                picAvatar.Image = null; // Gán null nếu không có đường dẫn
            }
        }


        private void LoadUserInfo()
        {
            // LoadUserInfo chỉ cần gọi RefreshAdminInfo()
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUserType != SessionManager.UserType.Admin)
            {
                MessageBox.Show("Vui lòng đăng nhập với tư cách Admin!");
                this.Close();
                return;
            }
            RefreshAdminInfo();
        }

        private void DangXuat()
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SessionManager.Logout();
                Application.Restart();
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Name = "frmAdminDashboard";
            this.Load += new System.EventHandler(this.frmAdminDashboard_Load);
            this.ResumeLayout(false);
        }

        private void frmAdminDashboard_Load(object sender, EventArgs e)
        {
        }
    }
}