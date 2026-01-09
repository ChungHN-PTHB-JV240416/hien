using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using QuanLyBanDienThoai.Models;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Utils;
using QuanLyBanDienThoai.Forms.Admin;
using System.Drawing.Drawing2D;

namespace QuanLyBanDienThoai.Forms
{
    public partial class frmCuaHang : Form
    {
        // Khai báo Controls 
        private MaterialLabel lblTitle;
        private TableLayoutPanel tblLayoutMain;
        private FlowLayoutPanel pnlProductCatalogue;
        private MaterialTextBox txtTimKiemSP;
        private MaterialButton btnViewCart;
        private MaterialButton btnLogout;
        private MaterialButton btnLichSuMua;
        private Panel pnlHeader;

        // Controls cho Phân trang
        private FlowLayoutPanel pnlPagination;
        private MaterialButton btnPrev, btnNext;
        private MaterialLabel lblPageInfo;

        private MaterialButton btnUserAccount;
        // CONTROLS MỚI CHO AVATAR USER
        private PictureBox picUserAvatar;
        private Label lblUserNameHeader;


        // Data & Logic
        private DataAccess dataAccess;
        private List<DienThoai> availableProducts = new List<DienThoai>();
        private List<DienThoai> filteredProducts = new List<DienThoai>();
        private int currentPage = 1;
        private const int pageSize = 10;

        public frmCuaHang()
        {
            dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout();
            this.Text = "Shop Điện Thoại Online";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            LoadRealProductData();
        }

        private void InitializeLayout()
        {
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.Padding = new Padding(0);

            // ==================== 1. LAYOUT CHÍNH (Header cố định, Content cuộn) ====================
            tblLayoutMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
            };
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));  // Header & Search
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));   // Pagination
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Catalogue
            this.Controls.Add(tblLayoutMain);

            // --- Hàng 0: HEADER & SEARCH ---
            pnlHeader = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            tblLayoutMain.Controls.Add(pnlHeader, 0, 0);

            // Cấu trúc 5 cột: [Title] [Tên User] [Hồ sơ] [Avatar] [Logout]
            var tblHeaderInner = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 2, Padding = new Padding(15) };
            tblHeaderInner.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); // Hàng 0: Title, Avatar, Logout
            tblHeaderInner.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); // Hàng 1: Search, Lịch sử, Giỏ hàng

            tblHeaderInner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40)); // Cột 0: Title/Search
            tblHeaderInner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20)); // Cột 1: (Giữ chỗ)
            tblHeaderInner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100)); // Cột 2: Hồ sơ
            tblHeaderInner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50)); // Cột 3: Avatar
            tblHeaderInner.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); // Cột 4: Logout

            // Hàng 0, Cột 0: Tiêu đề
            lblTitle = new MaterialLabel
            {
                Text = $"SHOP ĐIỆN THOẠI ONLINE",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 63, 159),
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill
            };
            tblHeaderInner.Controls.Add(lblTitle, 0, 0);

            // Hàng 0, Cột 1: Tên User
            lblUserNameHeader = new Label { ForeColor = Color.Black, Font = new Font("Segoe UI", 10F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill };
            tblHeaderInner.Controls.Add(lblUserNameHeader, 1, 0);

            // Hàng 0, Cột 2: Nút Hồ sơ
            btnUserAccount = CreateActionButton("HỒ SƠ", Primary.Indigo500, 100);
            btnUserAccount.Click += (s, e) => OpenUserProfileForm();
            btnUserAccount.Dock = DockStyle.Fill;
            tblHeaderInner.Controls.Add(btnUserAccount, 2, 0);

            // Hàng 0, Cột 3: AVATAR (Kịch phải)
            picUserAvatar = new PictureBox { Size = new Size(35, 35), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.LightGray, Margin = new Padding(5, 5, 0, 0) };
            picUserAvatar.Paint += (s, e) => RoundPictureBox(e.Graphics, picUserAvatar.Width, picUserAvatar.Height);
            tblHeaderInner.Controls.Add(picUserAvatar, 3, 0);

            // Hàng 0, Cột 4: Nút Đăng xuất (Kịch phải)
            btnLogout = CreateActionButton("LOGOUT", Primary.Red500, 120);
            btnLogout.Margin = new Padding(0);
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.Click += (s, e) => DangXuat();
            tblHeaderInner.Controls.Add(btnLogout, 4, 0);


            // Hàng 1, Cột 0: Thanh Tìm kiếm
            txtTimKiemSP = CreateMaterialTextBox("Tìm kiếm sản phẩm theo tên hoặc hãng...", false, 35);
            txtTimKiemSP.Margin = new Padding(0);
            txtTimKiemSP.TextChanged += (s, e) => { currentPage = 1; FilterProducts(); };
            tblHeaderInner.Controls.Add(txtTimKiemSP, 0, 1);

            // Hàng 1, Cột 1: Lịch sử Mua
            btnLichSuMua = CreateActionButton("LỊCH SỬ MUA HÀNG", Primary.Grey500, 150);
            btnLichSuMua.Margin = new Padding(5, 0, 0, 0); // Margin phải để cách nút Hồ sơ
            btnLichSuMua.Click += (s, e) => OpenLichSuMua();
            tblHeaderInner.Controls.Add(btnLichSuMua, 1, 1);

            // Hàng 1, Cột 2: Giỏ hàng
            btnViewCart = CreateActionButton("GIỎ HÀNG (0)", Primary.Pink200, 120);
            btnViewCart.Margin = new Padding(5, 0, 0, 0);
            btnViewCart.Click += (s, e) => OpenCartForm();
            tblHeaderInner.Controls.Add(btnViewCart, 2, 1);
            tblHeaderInner.SetColumnSpan(btnViewCart, 3); // Giỏ hàng chiếm 3 cột cuối


            pnlHeader.Controls.Add(tblHeaderInner);

            // --- Hàng 1: PHÂN TRANG (PAGINATION) ---
            pnlPagination = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(15, 5, 15, 5),
                BackColor = Color.White
            };
            btnPrev = CreateActionButton("< TRƯỚC", Primary.Grey500, 100);
            btnNext = CreateActionButton("SAU >", Primary.Grey500, 100);
            lblPageInfo = new MaterialLabel { Text = "Trang 1/1", AutoSize = true, TextAlign = ContentAlignment.MiddleCenter, Margin = new Padding(10, 8, 10, 0) };

            btnPrev.Click += (s, e) => { currentPage--; DisplayCurrentPage(); };
            btnNext.Click += (s, e) => { currentPage++; DisplayCurrentPage(); };

            pnlPagination.Controls.Add(btnPrev);
            pnlPagination.Controls.Add(lblPageInfo);
            pnlPagination.Controls.Add(btnNext);

            tblLayoutMain.Controls.Add(pnlPagination, 0, 1);


            // --- Hàng 2: CATALOGUE SẢN PHẨM (CONTAINER CHÍNH) ---
            var pnlContentWrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15), BackColor = Color.FromArgb(245, 245, 245), AutoScroll = true };
            tblLayoutMain.Controls.Add(pnlContentWrapper, 0, 2);

            pnlProductCatalogue = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                MinimumSize = new Size(800, 100),
            };
            pnlContentWrapper.Controls.Add(pnlProductCatalogue);
        }

        private void RoundPictureBox(Graphics g, int w, int h)
        {
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, w - 1, h - 1);
                picUserAvatar.Region = new Region(gp);
            }
        }

        // HÀM MỚI ĐỊNH NGHĨA ĐỂ LÀM MỚI THÔNG TIN USER
        private void RefreshUserInfo()
        {
            var user = SessionManager.CurrentUser;
            if (user == null) return;

            // 1. Cập nhật tên
            lblUserNameHeader.Text = user.TenKH;
            btnLogout.Text = $"LOGOUT";
            btnUserAccount.Text = $"HỒ SƠ";

            // 2. Cập nhật ảnh đại diện
            if (!string.IsNullOrEmpty(user.AnhDaiDienURL) && File.Exists(user.AnhDaiDienURL))
            {
                try
                {
                    // Sử dụng cách đọc không khóa file
                    using (var stream = new MemoryStream(File.ReadAllBytes(user.AnhDaiDienURL)))
                    {
                        picUserAvatar.Image = Image.FromStream(stream);
                    }
                }
                catch
                {
                    picUserAvatar.Image = null; // Gán null nếu lỗi file
                }
            }
            else
            {
                picUserAvatar.Image = null; // Gán null nếu không có đường dẫn
            }
        }

        private void OpenUserProfileForm()
        {
            if (SessionManager.CurrentUser == null)
            {
                MessageBox.Show("Vui lòng đăng nhập để xem thông tin cá nhân.", "Thông báo");
                return;
            }

            // Mở form Profile
            frmThongTinCaNhan frm = new frmThongTinCaNhan();

            // Tạm thời, ta chỉ refresh sau khi form đóng
            frm.ShowDialog(this);

            RefreshUserInfo(); // Tải lại thông tin sau khi form đóng
            LoadRealProductData(); // Tải lại catalogue (để cập nhật giỏ hàng)
        }

        private void LoadRealProductData()
        {
            try
            {
                availableProducts = dataAccess.GetDienThoais();
                FilterProducts(); // Tải và hiển thị trang đầu tiên
                UpdateCartButtonDisplay();
                RefreshUserInfo(); // Gọi lại để đảm bảo tên user được load
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterProducts()
        {
            string keyword = txtTimKiemSP.Text.ToLowerInvariant();

            filteredProducts = availableProducts
                .Where(p => p.TenDT.ToLowerInvariant().Contains(keyword) || p.MaDT.ToLowerInvariant().Contains(keyword) || (p.TenHangSX != null && p.TenHangSX.ToLowerInvariant().Contains(keyword)))
                .ToList();

            currentPage = 1;
            DisplayCurrentPage();
        }

        private void DisplayCurrentPage()
        {
            pnlProductCatalogue.SuspendLayout();
            pnlProductCatalogue.Controls.Clear();

            int totalItems = filteredProducts.Count;
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            if (currentPage < 1) currentPage = 1;
            if (currentPage > totalPages && totalPages > 0) currentPage = totalPages;

            int skip = (currentPage - 1) * pageSize;
            var productsOnPage = filteredProducts.Skip(skip).Take(pageSize).ToList();

            foreach (var p in productsOnPage)
            {
                if (p.SoLuongTon > 0)
                {
                    var productCard = CreateProductCard(p);
                    pnlProductCatalogue.Controls.Add(productCard);
                }
            }

            UpdatePaginationControls(totalItems, totalPages);
            pnlProductCatalogue.ResumeLayout();

            if (pnlProductCatalogue.Parent != null)
            {
                pnlProductCatalogue.Parent.Refresh();
            }
        }

        private void UpdatePaginationControls(int totalItems, int totalPages)
        {
            lblPageInfo.Text = $"Trang {currentPage}/{totalPages} ({totalItems} Sản phẩm)";
            btnPrev.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
            pnlPagination.Visible = totalPages > 1;
        }

        private MaterialCard CreateProductCard(DienThoai product)
        {
            var card = new MaterialCard
            {
                Width = 240,
                Height = 330,
                Padding = new Padding(10),
                Margin = new Padding(5, 10, 5, 10), // Giữ margin nhỏ
                Cursor = Cursors.Hand,
                Tag = product
            };

            var tbl = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 6 };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 180)); // Ảnh
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));  // Tên (Dòng 1)
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));  // Hãng SX (Dòng 2)
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));  // Giá (Dòng 3)
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); // Nút Thêm/Tồn kho (Dòng 4)

            // 1. Ảnh
            var pic = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White };
            if (!string.IsNullOrEmpty(product.HinhAnhURL) && File.Exists(product.HinhAnhURL))
            {
                try
                {
                    using (var stream = new FileStream(product.HinhAnhURL, FileMode.Open, FileAccess.Read))
                    {
                        pic.Image = (Image)Image.FromStream(stream).Clone();
                    }
                }
                catch { pic.Image = null; }
            }
            tbl.Controls.Add(pic, 0, 0);

            // 2. Tên Sản phẩm
            var lblTen = CreateMaterialLabel(product.TenDT, true);
            lblTen.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            tbl.Controls.Add(lblTen, 0, 1);

            // 3. Hãng Sản Xuất
            var lblHangSX = CreateMaterialLabel("Hãng: " + product.TenHangSX, false);
            lblHangSX.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblHangSX.ForeColor = Color.Gray;
            tbl.Controls.Add(lblHangSX, 0, 2);

            // 4. Giá
            var lblGia = CreateMaterialLabel(product.GiaBan.ToString("N0") + " VNĐ", true);
            lblGia.ForeColor = Color.Red;
            lblGia.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            tbl.Controls.Add(lblGia, 0, 3);

            // 5. Nút Thêm/Tồn kho
            var pnlBuy = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = new Padding(0, 5, 0, 0) };
            pnlBuy.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            pnlBuy.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55)); // Nút MUA (55%)
            pnlBuy.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45)); // Tồn kho (45%)

            var btnAddToCart = CreateActionButton("MUA", Primary.Green500, 140);
            btnAddToCart.Tag = product;
            btnAddToCart.Click += (s, e) => AddProductToCart(product);

            // Tồn kho: Đảm bảo căn phải để chữ Tồn: [số lượng] không bị cắt
            var lblTonKho = new MaterialLabel
            {
                Text = $"Còn: {product.SoLuongTon}",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic)
            };


            pnlBuy.Controls.Add(btnAddToCart, 0, 0);
            pnlBuy.Controls.Add(lblTonKho, 1, 0);

            tbl.Controls.Add(pnlBuy, 0, 4);

            card.Controls.Add(tbl);
            return card;
        }

        // --- CART LOGIC (DB Interaction) ---

        private void AddProductToCart(DienThoai product, int quantity = 1)
        {
            if (SessionManager.CurrentUserType != SessionManager.UserType.User || SessionManager.CurrentUser == null)
            {
                MessageBox.Show("Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng.", "Lỗi phiên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maKH = SessionManager.CurrentUser.MaKH;
                string maHD = dataAccess.GetOrCreateCart(maKH);

                dataAccess.AddItemToCart(maHD, product, quantity); // HÀM NÀY ĐÃ CÓ TRONG DataAccess

                LoadRealProductData();
                UpdateCartButtonDisplay();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm vào giỏ hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartButtonDisplay()
        {
            if (SessionManager.CurrentUser == null) return;
            try
            {
                HoaDon cart = dataAccess.GetCart(SessionManager.CurrentUser.MaKH);
                if (cart != null)
                {
                    var listChiTiet = dataAccess.GetChiTietHoaDons(cart.MaHD);
                    int itemCount = listChiTiet?.Sum(ct => ct.SoLuong) ?? 0;
                    btnViewCart.Text = $"GIỎ HÀNG ({itemCount})";
                }
                else
                {
                    btnViewCart.Text = "GIỎ HÀNG (0)";
                }
            }
            catch { /* Bỏ qua lỗi hiển thị */ }
        }


        // --- NAVIGATION & UTILS ---

        private void OpenCartForm()
        {
            if (SessionManager.CurrentUser == null)
            {
                MessageBox.Show("Vui lòng đăng nhập để xem giỏ hàng.", "Thông báo");
                return;
            }
            frmGioHang frm = new frmGioHang();
            frm.ShowDialog(this);

            LoadRealProductData();
            UpdateCartButtonDisplay();
        }

        private void OpenLichSuMua()
        {
            if (SessionManager.CurrentUser == null)
            {
                MessageBox.Show("Vui lòng đăng nhập để xem lịch sử mua hàng.", "Thông báo");
                return;
            }
            try
            {
                frmLichSuMua frm = new frmLichSuMua(SessionManager.CurrentUser.MaKH);
                frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở Form Lịch Sử Mua. Lỗi: " + ex.Message);
            }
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

        // ==================== HÀM TIỆN ÍCH ====================

        private MaterialTextBox CreateMaterialTextBox(string hint, bool readOnly, int height)
        {
            return new MaterialTextBox { Hint = hint, Dock = DockStyle.Fill, Height = height, Margin = new Padding(5), ReadOnly = readOnly };
        }
        private MaterialLabel CreateMaterialLabel(string text, bool bold = false)
        {
            return new MaterialLabel { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10F, bold ? FontStyle.Bold : FontStyle.Regular) };
        }
        private MaterialButton CreateActionButton(string text, Primary primaryColor, int width)
        {
            bool useAccent = (primaryColor == Primary.Pink200 || primaryColor == Primary.Red500);
            var btn = new MaterialButton
            {
                Text = text,
                Width = width,
                Height = 35,
                Margin = new Padding(5, 5, 5, 5),
                Type = MaterialButton.MaterialButtonType.Contained,
                UseAccentColor = useAccent
            };
            return btn;
        }

        // --- DESIGNER CODE ---
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "frmCuaHang";
            this.Load += new System.EventHandler(this.frmCuaHang_Load);
            this.ResumeLayout(false);
        }

        private void frmCuaHang_Load(object sender, EventArgs e)
        {

        }
    }
}