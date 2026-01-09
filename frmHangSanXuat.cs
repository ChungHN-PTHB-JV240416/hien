using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Models;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyBanDienThoai.Forms.Admin
{
    public partial class frmHangSanXuat : Form
    {
        // Khai báo controls (sử dụng MaterialSkin.Controls)
        private MaterialLabel lblTitle;
        private TableLayoutPanel tblLayoutMain;
        private MaterialCard cardData;
        private DataGridView dgvHangSX;
        private MaterialTextBox txtTimKiem;
        private MaterialTextBox txtMaHang;
        private MaterialTextBox txtTenHang;
        private MaterialButton btnThem;
        private MaterialButton btnSua;
        private MaterialButton btnXoa;
        private MaterialButton btnReset;

        // Khai báo Data Access và Data List
        private DataAccess dataAccess;
        private List<HangSanXuat> manufacturerList;

        public frmHangSanXuat()
        {
            dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout();
            this.Text = "Quản Lý Hãng Sản Xuất";
            LoadData();
        }

        private void InitializeLayout()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Padding = new Padding(15);

            // ==================== LAYOUT CHÍNH (4 Hàng) ====================
            tblLayoutMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
            };
            // ĐIỀU CHỈNH: Giảm chiều cao Hàng 0 xuống 40px
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));   // Hàng 0: Tiêu đề
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));   // Hàng 1: Tìm kiếm 
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
            this.Controls.Add(tblLayoutMain);

            // --- 1. Tiêu đề (Hàng 0) ---
            lblTitle = new MaterialLabel
            {
                Text = "QUẢN LÝ HÃNG SẢN XUẤT",
                // QUAN TRỌNG: Giảm Font Size từ 16F xuống 14F
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 63, 159),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                TextAlign = ContentAlignment.MiddleCenter, // Căn giữa nội dung
                Margin = new Padding(0, 0, 0, 0)
            };
            tblLayoutMain.Controls.Add(lblTitle, 0, 0);

            // --- 2. Tìm kiếm (Hàng 1) ---
            txtTimKiem = CreateMaterialTextBox("Nhập tên hãng để tìm kiếm...", false, 48);
            txtTimKiem.Margin = new Padding(0, 5, 0, 5); // Margin 5px trên dưới
            txtTimKiem.TextChanged += (s, e) => FilterData(txtTimKiem.Text);
            tblLayoutMain.Controls.Add(txtTimKiem, 0, 1);

            // --- 3. DGV (Hàng 2) ---
            cardData = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 10), Padding = new Padding(5), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardData, 0, 2);

            dgvHangSX = CreateDataGridView();
            dgvHangSX.SelectionChanged += (s, e) => LoadSelectedToInput();
            cardData.Controls.Add(dgvHangSX);

            // --- 4. Input & Buttons (Hàng 3) ---
            MaterialCard cardInputControls = new MaterialCard { Dock = DockStyle.Fill, Padding = new Padding(15), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardInputControls, 0, 3);

            var tblBottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            cardInputControls.Controls.Add(tblBottom);

            var flowInput = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0) };
            txtMaHang = CreateMaterialTextBox("Mã hãng", true, 48);
            txtTenHang = CreateMaterialTextBox("Tên hãng", false, 48);
            flowInput.Controls.Add(txtMaHang);
            flowInput.Controls.Add(txtTenHang);
            tblBottom.Controls.Add(flowInput, 0, 0);

            var flowButtons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Padding = new Padding(5) };
            btnThem = CreateActionButton("THÊM MỚI", Primary.Indigo500, 120);
            btnSua = CreateActionButton("CẬP NHẬT", Primary.Blue500, 120);
            btnXoa = CreateActionButton("XOÁ", Primary.Red500, 120);
            btnReset = CreateActionButton("LÀM MỚI", Primary.Grey500, 120);

            // GÁN CÁC HÀM LOGIC
            btnThem.Click += (s, e) => AddManufacturer();
            btnSua.Click += (s, e) => UpdateManufacturer();
            btnXoa.Click += (s, e) => DeleteManufacturer();
            btnReset.Click += (s, e) => ResetForm();

            flowButtons.Controls.Add(btnThem);
            flowButtons.Controls.Add(btnSua);
            flowButtons.Controls.Add(btnXoa);
            flowButtons.Controls.Add(btnReset);
            tblBottom.Controls.Add(flowButtons, 1, 0);

            ResetForm();
        }

        // --- HÀM LOAD VÀ HIỂN THỊ DỮ LIỆU (READ) ---
        private void LoadData()
        {
            try
            {
                manufacturerList = dataAccess.GetHangSanXuats();
                DisplayData(manufacturerList);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách hãng sản xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayData(List<HangSanXuat> list)
        {
            dgvHangSX.DataSource = null;
            if (list == null) return;

            // Gán DataSource để hiển thị danh sách
            dgvHangSX.DataSource = list.Select(h => new
            {
                h.MaHangSX,
                h.TenHangSX
            }).ToList();
            SetupDGVColumns();
        }

        private void SetupDGVColumns()
        {
            if (dgvHangSX.Columns.Count > 0)
            {
                dgvHangSX.Columns[0].HeaderText = "Mã Hãng";
                dgvHangSX.Columns[1].HeaderText = "Tên Hãng Sản Xuất";
                dgvHangSX.AutoResizeColumns();
            }
        }

        private void ResetForm()
        {
            txtMaHang.Clear();
            txtTenHang.Clear();
            // QUAN TRỌNG: Đặt lại ReadOnly = false để cho phép nhập Mã mới (Thêm)
            txtMaHang.ReadOnly = false;
            dgvHangSX.ClearSelection();
        }

        private void LoadSelectedToInput()
        {
            // Kiểm tra xem có dòng nào đang được chọn không
            if (dgvHangSX.CurrentRow != null && dgvHangSX.CurrentRow.Cells.Count > 0)
            {
                // Lấy Mã HSX từ dòng đang được chọn
                string maHSX = dgvHangSX.CurrentRow.Cells["MaHangSX"].Value?.ToString();

                var selectedManufacturer = manufacturerList.FirstOrDefault(h => h.MaHangSX == maHSX);

                if (selectedManufacturer != null)
                {
                    txtMaHang.Text = selectedManufacturer.MaHangSX;
                    txtTenHang.Text = selectedManufacturer.TenHangSX;
                    // QUAN TRỌNG: Đặt ReadOnly = true để khóa Mã khi Sửa/Xóa
                    txtMaHang.ReadOnly = true;
                }
            }
        }

        // --- LOGIC CRUD (CREATE, UPDATE, DELETE) ---

        private void AddManufacturer()
        {
            // Nếu txtMaHang đang ReadOnly, tức là user đang cố gắng thêm khi chưa reset form
            if (txtMaHang.ReadOnly == true)
            {
                MessageBox.Show("Vui lòng nhấn nút LÀM MỚI để xóa dữ liệu cũ và nhập Mã hãng mới.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMaHang.Text) || string.IsNullOrWhiteSpace(txtTenHang.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên hãng sản xuất.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HangSanXuat hsx = new HangSanXuat
            {
                MaHangSX = txtMaHang.Text.Trim(),
                TenHangSX = txtTenHang.Text.Trim()
            };

            try
            {
                dataAccess.AddHangSanXuat(hsx);
                MessageBox.Show("Thêm hãng sản xuất thành công!", "Thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                // Thông báo lỗi cụ thể (ví dụ: Manufacturer ID already exists.)
                MessageBox.Show("Lỗi khi thêm hãng sản xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateManufacturer()
        {
            // Phải ở trạng thái ReadOnly == true (đã chọn dòng) mới được cập nhật
            if (txtMaHang.ReadOnly == false)
            {
                MessageBox.Show("Vui lòng chọn một hãng trong danh sách để cập nhật.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenHang.Text))
            {
                MessageBox.Show("Tên hãng không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            HangSanXuat hsx = new HangSanXuat
            {
                MaHangSX = txtMaHang.Text.Trim(),
                TenHangSX = txtTenHang.Text.Trim()
            };

            try
            {
                dataAccess.UpdateHangSanXuat(hsx);
                MessageBox.Show("Cập nhật hãng sản xuất thành công!", "Thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật hãng sản xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteManufacturer()
        {
            // Phải ở trạng thái ReadOnly == true (đã chọn dòng) mới được xóa
            if (txtMaHang.ReadOnly == false)
            {
                MessageBox.Show("Vui lòng chọn một hãng cần xóa.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHSX = txtMaHang.Text.Trim();
            var result = MessageBox.Show($"Xác nhận xóa hãng {maHSX}? Thao tác này sẽ thất bại nếu có điện thoại liên quan.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    dataAccess.DeleteHangSanXuat(maHSX);
                    MessageBox.Show("Xóa hãng sản xuất thành công!", "Thành công");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa hãng sản xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FilterData(string keyword)
        {
            string kw = keyword.ToLower();
            var filteredList = manufacturerList.Where(h => h.TenHangSX.ToLower().Contains(kw)).ToList();
            DisplayData(filteredList);
        }

        // --- HÀM TIỆN ÍCH ---
        private DataGridView CreateDataGridView()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(48, 63, 159), ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold) },
            };
        }
        private MaterialTextBox CreateMaterialTextBox(string hint, bool readOnly = false, int height = 48)
        {
            return new MaterialTextBox { Hint = hint, Width = 300, Height = height, Margin = new Padding(0, 5, 0, 5), ReadOnly = readOnly };
        }
        private MaterialButton CreateActionButton(string text, Primary primaryColor, int width)
        {
            var btn = new MaterialButton { Text = text, Width = width, Height = 35, Margin = new Padding(5), Type = MaterialButton.MaterialButtonType.Contained, UseAccentColor = (primaryColor == Primary.Red500) };
            return btn;
        }

        // --- DESIGNER CODE ---
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Name = "frmHangSanXuat";
            this.Load += new System.EventHandler(this.frmHangSanXuat_Load);
            this.ResumeLayout(false);
        }
        private void frmHangSanXuat_Load(object sender, EventArgs e) { }
    }
}