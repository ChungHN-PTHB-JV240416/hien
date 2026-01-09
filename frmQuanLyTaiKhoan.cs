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
    public partial class frmQuanLyTaiKhoan : Form
    {
        private MaterialLabel lblTitle;
        private TableLayoutPanel tblLayoutMain;
        private MaterialCard cardData;
        private MaterialCard cardInputControls;
        private DataGridView dgvKhachHang;
        private MaterialTextBox txtTimKiem;
        private MaterialTextBox txtMaKH, txtTenKH, txtSDT, txtDiaChi, txtEmail;
        private MaterialButton btnThem, btnSua, btnXoa, btnReset, btnKhoaMo;

        private DataAccess dataAccess;
        private List<KhachHang> customerList;

        public frmQuanLyTaiKhoan()
        {
            dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout();
            this.Text = "Quản Lý Tài Khoản (Khách Hàng)";
            LoadData();
        }

        private void InitializeLayout()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Padding = new Padding(15);

            tblLayoutMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
            };
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            this.Controls.Add(tblLayoutMain);

            lblTitle = new MaterialLabel
            {
                Text = "QUẢN LÝ TÀI KHOẢN KHÁCH HÀNG",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 63, 159),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                TextAlign = ContentAlignment.MiddleCenter
            };
            tblLayoutMain.Controls.Add(lblTitle, 0, 0);

            txtTimKiem = CreateMaterialTextBox("Nhập tên, SĐT khách hàng để tìm kiếm...", false, 48);
            txtTimKiem.Margin = new Padding(0, 5, 0, 5);
            txtTimKiem.TextChanged += (s, e) => FilterData(txtTimKiem.Text);
            tblLayoutMain.Controls.Add(txtTimKiem, 0, 1);

            cardData = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 10), Padding = new Padding(5), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardData, 0, 2);
            dgvKhachHang = CreateDataGridView();
            dgvKhachHang.SelectionChanged += (s, e) => LoadSelectedToInput();
            cardData.Controls.Add(dgvKhachHang);

            cardInputControls = new MaterialCard { Dock = DockStyle.Fill, Padding = new Padding(15), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardInputControls, 0, 3);

            var tblBottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            cardInputControls.Controls.Add(tblBottom);

            var tblInput = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(0) };
            tblInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            txtMaKH = CreateMaterialTextBox("Mã khách hàng", true, 48);
            txtTenKH = CreateMaterialTextBox("Tên khách hàng", false, 48);
            txtSDT = CreateMaterialTextBox("Số điện thoại", false, 48);
            txtDiaChi = CreateMaterialTextBox("Địa chỉ", false, 48);
            txtEmail = CreateMaterialTextBox("Email", false, 48);

            tblInput.Controls.Add(txtMaKH, 0, 0);
            tblInput.Controls.Add(txtTenKH, 1, 0);
            tblInput.Controls.Add(txtSDT, 0, 1);
            tblInput.Controls.Add(txtDiaChi, 1, 1);
            tblInput.Controls.Add(txtEmail, 0, 2);

            tblBottom.Controls.Add(tblInput, 0, 0);

            var flowButtons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10) };
            btnThem = CreateActionButton("THÊM MỚI", Primary.Indigo500, 140);
            btnSua = CreateActionButton("CẬP NHẬT", Primary.Blue500, 140);
            btnXoa = CreateActionButton("XOÁ", Primary.Red500, 140);
            btnReset = CreateActionButton("LÀM MỚI", Primary.Grey500, 140);
            btnKhoaMo = CreateActionButton("KHÓA/MỞ", Primary.Orange500, 140);

            btnThem.Click += (s, e) => AddCustomer();
            btnSua.Click += (s, e) => UpdateCustomer();
            btnXoa.Click += (s, e) => DeleteCustomer();
            btnReset.Click += (s, e) => ResetForm();
            btnKhoaMo.Click += (s, e) => ToggleAccountStatus();

            flowButtons.Controls.Add(btnThem);
            flowButtons.Controls.Add(btnSua);
            flowButtons.Controls.Add(btnXoa);
            flowButtons.Controls.Add(btnReset);
            flowButtons.Controls.Add(btnKhoaMo);
            tblBottom.Controls.Add(flowButtons, 1, 0);

            ResetForm();
        }

        private void LoadData()
        {
            try
            {
                customerList = dataAccess.GetKhachHangs();
                DisplayData(customerList);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayData(List<KhachHang> list)
        {
            dgvKhachHang.DataSource = null;
            if (list == null) return;

            dgvKhachHang.DataSource = list.Select(kh => new
            {
                kh.MaKH,
                kh.TenKH,
                kh.Email,
                kh.SDT,
                kh.DiaChi,
                NgayTao = kh.NgayTao?.ToString("dd/MM/yyyy") ?? "N/A",
                kh.TrangThai
            }).ToList();
            SetupDGVColumns();
        }

        private void SetupDGVColumns()
        {
            if (dgvKhachHang.Columns.Count > 0)
            {
                dgvKhachHang.Columns[0].HeaderText = "Mã KH";
                dgvKhachHang.Columns[1].HeaderText = "Tên Khách Hàng";
                dgvKhachHang.Columns[2].HeaderText = "Email";
                dgvKhachHang.Columns[3].HeaderText = "SĐT";
                dgvKhachHang.Columns[4].HeaderText = "Địa Chỉ";
                dgvKhachHang.Columns[5].HeaderText = "Ngày Tạo";
                dgvKhachHang.Columns[6].HeaderText = "Trạng Thái";
                dgvKhachHang.AutoResizeColumns();
            }
        }

        private void ResetForm()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtMaKH.ReadOnly = false;
            txtEmail.ReadOnly = false;
            dgvKhachHang.ClearSelection();
            btnKhoaMo.Text = "KHÓA/MỞ";
        }

        private void LoadSelectedToInput()
        {
            if (dgvKhachHang.CurrentRow != null && dgvKhachHang.CurrentRow.Cells.Count > 0)
            {
                string maKH = dgvKhachHang.CurrentRow.Cells["MaKH"].Value?.ToString();

                var selectedCustomer = customerList.FirstOrDefault(kh => kh.MaKH == maKH);

                if (selectedCustomer != null)
                {
                    txtMaKH.Text = selectedCustomer.MaKH;
                    txtTenKH.Text = selectedCustomer.TenKH;
                    txtSDT.Text = selectedCustomer.SDT;
                    txtDiaChi.Text = selectedCustomer.DiaChi;
                    txtEmail.Text = selectedCustomer.Email;

                    txtMaKH.ReadOnly = true;
                    txtEmail.ReadOnly = true;

                    btnKhoaMo.Text = selectedCustomer.TrangThai == "Active" ? "KHÓA TÀI KHOẢN" : "MỞ TÀI KHOẢN";
                }
            }
        }

        private void AddCustomer()
        {
            if (txtMaKH.ReadOnly == true)
            {
                MessageBox.Show("Vui lòng nhấn nút LÀM MỚI trước khi thêm khách hàng mới.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMaKH.Text) || string.IsNullOrWhiteSpace(txtTenKH.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã KH, Tên KH và Email.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            KhachHang kh = new KhachHang
            {
                MaKH = txtMaKH.Text.Trim(),
                TenKH = txtTenKH.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                MatKhau = "123456"
            };

            try
            {
                dataAccess.AddKhachHang(kh);
                MessageBox.Show("Thêm khách hàng thành công! Mật khẩu mặc định: 123456", "Thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCustomer()
        {
            if (txtMaKH.ReadOnly == false)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách để cập nhật.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                MessageBox.Show("Tên khách hàng không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            KhachHang kh = new KhachHang
            {
                MaKH = txtMaKH.Text.Trim(),
                TenKH = txtTenKH.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                AnhDaiDienURL = ""
            };

            try
            {
                dataAccess.UpdateKhachHang(kh);
                MessageBox.Show("Cập nhật thông tin khách hàng thành công!", "Thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteCustomer()
        {
            if (txtMaKH.ReadOnly == false)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng cần xóa.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKH = txtMaKH.Text.Trim();
            var result = MessageBox.Show($"Xác nhận xóa khách hàng {maKH}? Thao tác này sẽ thất bại nếu có hóa đơn liên quan.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    dataAccess.DeleteKhachHang(maKH);
                    MessageBox.Show("Xóa khách hàng thành công!", "Thành công");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ToggleAccountStatus()
        {
            if (txtMaKH.ReadOnly == false || string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để khóa/mở.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKH = txtMaKH.Text.Trim();
            var currentStatus = customerList.FirstOrDefault(kh => kh.MaKH == maKH)?.TrangThai;

            if (currentStatus == null) return;

            string newStatus = currentStatus == "Active" ? "Locked" : "Active";
            string action = newStatus == "Locked" ? "khóa" : "mở";

            var result = MessageBox.Show($"Xác nhận {action} tài khoản {maKH}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    dataAccess.UpdateKhachHangStatus(maKH, newStatus);
                    MessageBox.Show($"{action} tài khoản thành công!", "Thành công");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi {action} tài khoản: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FilterData(string keyword)
        {
            string kw = keyword.ToLower();
            var filteredList = customerList.Where(kh =>
                kh.TenKH.ToLower().Contains(kw) ||
                (kh.SDT != null && kh.SDT.ToLower().Contains(kw))
            ).ToList();
            DisplayData(filteredList);
        }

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

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "frmQuanLyTaiKhoan";
            this.Load += new System.EventHandler(this.frmKhachHang_Load);
            this.ResumeLayout(false);
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
        }
    }
}