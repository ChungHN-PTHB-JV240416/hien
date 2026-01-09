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
    public partial class frmNhanVien : Form
    {
        // Khai báo controls
        private MaterialLabel lblTitle;
        private TableLayoutPanel tblLayoutMain;
        private MaterialCard cardData;
        private MaterialCard cardInputControls;
        private DataGridView dgvNhanVien;
        private MaterialTextBox txtTimKiem;

        private MaterialTextBox txtMaNV, txtTenNV, txtSDT, txtDiaChi, txtChucVu;
        private MaterialButton btnThem, btnSua, btnXoa, btnReset;

        // Khai báo Data Access và Data List
        private DataAccess dataAccess;
        private List<NhanVien> employeeList;

        public frmNhanVien()
        {
            dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout();
            this.Text = "Quản Lý Nhân Viên";
            LoadData(); // Tải dữ liệu ban đầu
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
            // ĐIỀU CHỈNH: Giảm chiều cao Hàng 0 (40px) và tăng Hàng 1 (60px) cho tìm kiếm
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            this.Controls.Add(tblLayoutMain);

            // --- 1. Tiêu đề ---
            lblTitle = new MaterialLabel
            {
                Text = "QUẢN LÝ NHÂN VIÊN",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold), // GIẢM CỠ CHỮ
                ForeColor = Color.FromArgb(48, 63, 159),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                TextAlign = ContentAlignment.MiddleCenter // CĂN GIỮA
            };
            tblLayoutMain.Controls.Add(lblTitle, 0, 0);

            // --- 2. Tìm kiếm ---
            txtTimKiem = CreateMaterialTextBox("Nhập tên, SĐT nhân viên để tìm kiếm...", false, 48);
            txtTimKiem.Margin = new Padding(0, 5, 0, 5); // MARGIN ĐỂ ĐẨY XUỐNG
            txtTimKiem.TextChanged += (s, e) => FilterData(txtTimKiem.Text);
            tblLayoutMain.Controls.Add(txtTimKiem, 0, 1);

            // --- 3. Khu vực DGV ---
            cardData = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 10), Padding = new Padding(5), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardData, 0, 2);
            dgvNhanVien = CreateDataGridView();
            dgvNhanVien.SelectionChanged += (s, e) => LoadSelectedToInput();
            cardData.Controls.Add(dgvNhanVien);

            // --- 4. Khu vực Input & Buttons ---
            cardInputControls = new MaterialCard { Dock = DockStyle.Fill, Padding = new Padding(15), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardInputControls, 0, 3);

            var tblBottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            cardInputControls.Controls.Add(tblBottom);

            // Input Fields
            var tblInput = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(0) };
            tblInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            txtMaNV = CreateMaterialTextBox("Mã nhân viên", true, 48);
            txtTenNV = CreateMaterialTextBox("Tên nhân viên", false, 48);
            txtSDT = CreateMaterialTextBox("Số điện thoại", false, 48);
            txtDiaChi = CreateMaterialTextBox("Địa chỉ", false, 48);
            txtChucVu = CreateMaterialTextBox("Chức vụ", false, 48);

            tblInput.Controls.Add(txtMaNV, 0, 0);
            tblInput.Controls.Add(txtTenNV, 1, 0);
            tblInput.Controls.Add(txtSDT, 0, 1);
            tblInput.Controls.Add(txtDiaChi, 1, 1);
            tblInput.Controls.Add(txtChucVu, 0, 2);

            tblBottom.Controls.Add(tblInput, 0, 0);

            // Buttons
            var flowButtons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10) };
            btnThem = CreateActionButton("THÊM MỚI", Primary.Indigo500, 140);
            btnSua = CreateActionButton("CẬP NHẬT", Primary.Blue500, 140);
            btnXoa = CreateActionButton("XOÁ", Primary.Red500, 140);
            btnReset = CreateActionButton("LÀM MỚI", Primary.Grey500, 140);

            // GÁN CÁC HÀM LOGIC
            btnThem.Click += (s, e) => AddEmployee();
            btnSua.Click += (s, e) => UpdateEmployee();
            btnXoa.Click += (s, e) => DeleteEmployee();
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
                employeeList = dataAccess.GetNhanViens();
                DisplayData(employeeList);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayData(List<NhanVien> list)
        {
            dgvNhanVien.DataSource = null;
            if (list == null) return;

            dgvNhanVien.DataSource = list.Select(nv => new
            {
                nv.MaNV,
                nv.TenNV,
                nv.SDT,
                nv.ChucVu,
            }).ToList();
            SetupDGVColumns();
        }

        private void SetupDGVColumns()
        {
            if (dgvNhanVien.Columns.Count > 0)
            {
                dgvNhanVien.Columns[0].HeaderText = "Mã NV";
                dgvNhanVien.Columns[1].HeaderText = "Tên Nhân Viên";
                dgvNhanVien.Columns[2].HeaderText = "SĐT";
                dgvNhanVien.Columns[3].HeaderText = "Chức Vụ";
                dgvNhanVien.AutoResizeColumns();
            }
        }

        private void ResetForm()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtChucVu.Clear();
            txtMaNV.ReadOnly = false;
            dgvNhanVien.ClearSelection();
        }

        private void LoadSelectedToInput()
        {
            if (dgvNhanVien.CurrentRow != null && dgvNhanVien.CurrentRow.Cells.Count > 0)
            {
                string maNV = dgvNhanVien.CurrentRow.Cells["MaNV"].Value?.ToString();

                var selectedEmployee = employeeList.FirstOrDefault(nv => nv.MaNV == maNV);

                if (selectedEmployee != null)
                {
                    txtMaNV.Text = selectedEmployee.MaNV;
                    txtTenNV.Text = selectedEmployee.TenNV;
                    txtSDT.Text = selectedEmployee.SDT;
                    // LƯU Ý: Model NhanVien không có DiaChi, nên chỉ load các trường có sẵn
                    txtChucVu.Text = selectedEmployee.ChucVu;

                    txtMaNV.ReadOnly = true;
                }
            }
        }

        // --- LOGIC CRUD (CREATE, UPDATE, DELETE) ---

        private void AddEmployee()
        {
            if (txtMaNV.ReadOnly == true)
            {
                MessageBox.Show("Vui lòng nhấn nút LÀM MỚI trước khi thêm nhân viên mới.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã NV và Tên NV.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVien nv = new NhanVien
            {
                MaNV = txtMaNV.Text.Trim(),
                TenNV = txtTenNV.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                ChucVu = txtChucVu.Text.Trim(),
                AnhDaiDienURL = "" // Không cập nhật ảnh
            };

            try
            {
                dataAccess.AddNhanVien(nv);
                MessageBox.Show("Thêm nhân viên thành công!", "Thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateEmployee()
        {
            if (txtMaNV.ReadOnly == false)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên trong danh sách để cập nhật.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Tên nhân viên không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVien nv = new NhanVien
            {
                MaNV = txtMaNV.Text.Trim(),
                TenNV = txtTenNV.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                ChucVu = txtChucVu.Text.Trim(),
                AnhDaiDienURL = "" // Giữ nguyên
            };

            try
            {
                dataAccess.UpdateNhanVien(nv);
                MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteEmployee()
        {
            if (txtMaNV.ReadOnly == false)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên cần xóa.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNV = txtMaNV.Text.Trim();
            var result = MessageBox.Show($"Xác nhận xóa nhân viên {maNV}? Thao tác này sẽ thất bại nếu có hóa đơn hoặc tài khoản liên quan.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    dataAccess.DeleteNhanVien(maNV);
                    MessageBox.Show("Xóa nhân viên thành công!", "Thành công");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FilterData(string keyword)
        {
            string kw = keyword.ToLower();
            var filteredList = employeeList.Where(nv =>
                nv.TenNV.ToLower().Contains(kw) ||
                (nv.SDT != null && nv.SDT.ToLower().Contains(kw))
            ).ToList();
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
            return new MaterialTextBox { Hint = hint, Dock = DockStyle.Fill, Height = height, Margin = new Padding(5, 5, 5, 5), ReadOnly = readOnly };
        }
        private MaterialButton CreateActionButton(string text, Primary primaryColor, int width)
        {
            var btn = new MaterialButton { Text = text, Width = width, Height = 35, Margin = new Padding(0, 5, 0, 5), Type = MaterialButton.MaterialButtonType.Contained, UseAccentColor = (primaryColor == Primary.Red500) };
            return btn;
        }

        // --- DESIGNER CODE ---
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "frmNhanVien";
            this.Load += new System.EventHandler(this.frmNhanVien_Load);
            this.ResumeLayout(false);
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
        }
    }
}