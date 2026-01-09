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
    public partial class frmHoaDon : MaterialForm
    {
        private MaterialLabel lblTitle;
        private TableLayoutPanel tblLayoutMain;
        private MaterialCard cardHoaDon;
        private MaterialCard cardChiTiet;
        private DataGridView dgvHoaDon;
        private DataGridView dgvChiTiet;
        private MaterialTextBox txtTimKiem;
        private FlowLayoutPanel flowButtons;

        private MaterialButton btnXemCT, btnXoaHD, btnReset, btnCapNhatTrangThai;
        private MaterialComboBox cmbTrangThai; // ComboBox cho trạng thái

        private DataAccess dataAccess;
        private List<HoaDon> invoiceList;
        private HoaDon selectedHoaDon; // Hóa đơn đang được chọn

        public frmHoaDon()
        {
            dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout();
            this.Text = "Quản Lý Hóa Đơn";
            LoadInvoiceData(); // Tải dữ liệu khi khởi tạo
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
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            this.Controls.Add(tblLayoutMain);

            // --- 1. Tiêu đề ---
            lblTitle = new MaterialLabel
            {
                Text = "QUẢN LÝ HÓA ĐƠN",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 63, 159),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                TextAlign = ContentAlignment.MiddleCenter
            };
            tblLayoutMain.Controls.Add(lblTitle, 0, 0);

            // --- 2. Tìm kiếm ---
            txtTimKiem = CreateMaterialTextBox("Tìm kiếm hóa đơn theo Mã hoặc Tên khách hàng...", false, 48);
            txtTimKiem.Margin = new Padding(0, 5, 0, 5);
            txtTimKiem.TextChanged += (s, e) => FilterData(txtTimKiem.Text); // GỌI HÀM FILTERDATA ĐÃ FIX
            tblLayoutMain.Controls.Add(txtTimKiem, 0, 1);

            // --- 3. Khu vực DGV Hóa Đơn ---
            cardHoaDon = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 10), Padding = new Padding(5), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardHoaDon, 0, 2);
            dgvHoaDon = CreateDataGridView();
            dgvHoaDon.SelectionChanged += (s, e) => LoadDetailData();
            cardHoaDon.Controls.Add(dgvHoaDon);

            // --- 4. Khu vực Chi tiết (2 cột) ---
            var tblBottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0) };
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75));
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tblLayoutMain.Controls.Add(tblBottom, 0, 3);

            cardChiTiet = new MaterialCard { Dock = DockStyle.Fill, Padding = new Padding(5), BackColor = Color.White };
            dgvChiTiet = CreateDataGridView();
            cardChiTiet.Controls.Add(dgvChiTiet);
            tblBottom.Controls.Add(cardChiTiet, 0, 0);

            // --- FLOW BUTTONS ---
            flowButtons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10) };

            cmbTrangThai = CreateMaterialComboBox("Trạng thái", 180);
            cmbTrangThai.Items.AddRange(new object[] { "DaThanhToan", "DangVanChuyen", "DaGiaoHang", "HuyDon" });

            btnCapNhatTrangThai = CreateActionButton("CẬP NHẬT TT", Primary.Green500, 180);
            btnXemCT = CreateActionButton("XEM CHI TIẾT", Primary.Indigo500, 180);
            btnXoaHD = CreateActionButton("XOÁ HÓA ĐƠN", Primary.Red500, 180);
            btnReset = CreateActionButton("LÀM MỚI", Primary.Grey500, 180);

            btnCapNhatTrangThai.Click += (s, e) => UpdateInvoiceStatus();
            btnXemCT.Click += (s, e) => OpenChiTietForm();
            btnXoaHD.Click += (s, e) => DeleteHoaDon();
            btnReset.Click += (s, e) => LoadInvoiceData();

            flowButtons.Controls.Add(cmbTrangThai);
            flowButtons.Controls.Add(btnCapNhatTrangThai);
            flowButtons.Controls.Add(new Panel { Height = 10, BackColor = Color.Transparent, Margin = new Padding(0) }); // Dãn cách
            flowButtons.Controls.Add(btnXemCT);
            flowButtons.Controls.Add(btnXoaHD);
            flowButtons.Controls.Add(btnReset);
            tblBottom.Controls.Add(flowButtons, 1, 0);
        }

        // --- LOAD DỮ LIỆU ---
        private void LoadInvoiceData()
        {
            try
            {
                invoiceList = dataAccess.GetHoaDons();
                DisplayData(invoiceList);
                dgvChiTiet.DataSource = null; // Xóa chi tiết cũ khi tải lại
                selectedHoaDon = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayData(List<HoaDon> list)
        {
            dgvHoaDon.DataSource = null;
            if (list == null) return;

            var displayList = list.Select(hd => new
            {
                hd.MaHD,
                NgayLap = hd.NgayLap.ToString("dd/MM/yyyy HH:mm"),
                KhachHang = hd.TenKH ?? "N/A",
                TongTien = hd.TongTien.ToString("N0") + " VNĐ",
                NhanVien = hd.TenNV ?? "N/A",
                hd.TrangThai,
                hd.MaKH
            }).ToList();

            dgvHoaDon.DataSource = displayList;
            SetupHoaDonDGVColumns();
        }

        private void SetupHoaDonDGVColumns()
        {
            if (dgvHoaDon.Columns.Count > 0)
            {
                dgvHoaDon.Columns[0].HeaderText = "Mã HĐ";
                dgvHoaDon.Columns[1].HeaderText = "Ngày Lập";
                dgvHoaDon.Columns[2].HeaderText = "Khách Hàng";
                dgvHoaDon.Columns[3].HeaderText = "Tổng Tiền";
                dgvHoaDon.Columns[4].HeaderText = "Nhân Viên";
                dgvHoaDon.Columns[5].HeaderText = "Trạng Thái";
                dgvHoaDon.Columns[6].Visible = false;
                dgvHoaDon.AutoResizeColumns();
            }
        }

        // --- HIỂN THỊ CHI TIẾT KHI CHỌN DÒNG ---
        private void LoadDetailData()
        {
            if (dgvHoaDon.SelectedRows.Count == 0 || dgvHoaDon.CurrentRow == null)
            {
                dgvChiTiet.DataSource = null;
                selectedHoaDon = null;
                cmbTrangThai.SelectedIndex = -1;
                return;
            }

            try
            {
                string maHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();
                selectedHoaDon = invoiceList.FirstOrDefault(hd => hd.MaHD == maHD);

                var chiTietList = dataAccess.GetChiTietHoaDons(maHD);

                var displayList = chiTietList.Select(ct => new
                {
                    ct.TenDT,
                    ct.SoLuong,
                    DonGia = ct.DonGiaBan.ToString("N0") + " VNĐ",
                    ThanhTien = ct.ThanhTien.ToString("N0") + " VNĐ"
                }).ToList();

                dgvChiTiet.DataSource = displayList;
                SetupChiTietDGVColumns();

                // Hiển thị trạng thái hiện tại lên ComboBox
                cmbTrangThai.SelectedItem = selectedHoaDon.TrangThai;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvChiTiet.DataSource = null;
            }
        }

        private void SetupChiTietDGVColumns()
        {
            if (dgvChiTiet.Columns.Count > 0)
            {
                dgvChiTiet.Columns[0].HeaderText = "Sản phẩm";
                dgvChiTiet.Columns[1].HeaderText = "Số lượng";
                dgvChiTiet.Columns[2].HeaderText = "Đơn giá";
                dgvChiTiet.Columns[3].HeaderText = "Thành tiền";
                dgvChiTiet.AutoResizeColumns();
            }
        }

        // --- CHỨC NĂNG HÓA ĐƠN ---

        private void UpdateInvoiceStatus()
        {
            if (selectedHoaDon == null || cmbTrangThai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn và trạng thái mới.", "Thông báo");
                return;
            }

            string newStatus = cmbTrangThai.SelectedItem.ToString();
            string maHD = selectedHoaDon.MaHD;

            try
            {
                // HÀM NÀY ĐÃ CÓ TRONG DataAccess
                dataAccess.UpdateHoaDonStatus(maHD, newStatus);
                MessageBox.Show($"Cập nhật trạng thái hóa đơn {maHD} thành {newStatus} thành công!", "Thành công");
                LoadInvoiceData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật trạng thái: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenChiTietForm()
        {
            if (selectedHoaDon == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn.", "Thông báo");
                return;
            }
            try
            {
                // Mở Form chi tiết hóa đơn modal (frmChiTietHoaDon)
                frmChiTietHoaDon frm = new frmChiTietHoaDon(selectedHoaDon.MaHD);
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form chi tiết: " + ex.Message, "Lỗi");
            }
        }

        private void DeleteHoaDon()
        {
            if (selectedHoaDon == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn cần xóa.", "Thông báo");
                return;
            }

            var result = MessageBox.Show($"Xác nhận xóa hóa đơn {selectedHoaDon.MaHD}? Thao tác này sẽ hoàn lại tồn kho.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // HÀM NÀY ĐÃ CÓ TRONG DataAccess
                    dataAccess.DeleteHoaDon(selectedHoaDon.MaHD);

                    MessageBox.Show("Xóa hóa đơn thành công! (Vui lòng kiểm tra tồn kho nếu cần)", "Thành công");
                    LoadInvoiceData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- BỔ SUNG HÀM FILTERDATA (FIX CS0103) ---
        private void FilterData(string keyword)
        {
            string kw = keyword.ToLower();
            var filteredList = invoiceList.Where(hd =>
                hd.MaHD.ToLower().Contains(kw) ||
                (hd.TenKH != null && hd.TenKH.ToLower().Contains(kw))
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
            return new MaterialTextBox { Hint = hint, Dock = DockStyle.Fill, Height = height, Margin = new Padding(0, 5, 0, 5), ReadOnly = readOnly };
        }
        private MaterialComboBox CreateMaterialComboBox(string hint, int width)
        {
            var cmb = new MaterialComboBox { Hint = hint, Width = width, Height = 40, Margin = new Padding(5, 5, 5, 5) };
            return cmb;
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
            this.Name = "frmHoaDon";
            this.Load += new System.EventHandler(this.frmHoaDon_Load);
            this.ResumeLayout(false);
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
        }
    }
}