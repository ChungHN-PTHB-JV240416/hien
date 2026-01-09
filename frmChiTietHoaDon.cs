using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using System.Data;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Models;
using System.IO;
using OfficeOpenXml;

namespace QuanLyBanDienThoai.Forms.Admin
{
    public partial class frmChiTietHoaDon : Form
    {
        private MaterialLabel lblTitle, lblMaHD, lblNgayLap, lblTongTien, lblKhachHang, lblDiaChi, lblNhanVien;
        private TableLayoutPanel tblLayoutMain;
        private MaterialCard cardHeader, cardDetails;
        private DataGridView dgvChiTietHoaDon;
        private MaterialButton btnDong, btnIn;

        private string _maHoaDon;
        private DataAccess dataAccess;
        private DataSet invoiceDataSet;

        public frmChiTietHoaDon(string maHoaDon)
        {
            _maHoaDon = maHoaDon;
            dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout();
            this.Text = $"Chi Tiết Hóa Đơn {_maHoaDon}";
            this.StartPosition = FormStartPosition.CenterScreen;

            // KHÔNG GỌI LoadInvoiceData() Ở ĐÂY
        }

        private void frmChiTietHoaDon_Load(object sender, EventArgs e)
        {
            // Gọi LoadInvoiceData() ở đây, sau khi form đã được khởi tạo
            LoadInvoiceData();
        }

        private void LoadInvoiceData()
        {
            if (string.IsNullOrEmpty(_maHoaDon)) return;

            try
            {
                invoiceDataSet = dataAccess.GetHoaDonChiTietVaKhachHang(_maHoaDon);

                if (invoiceDataSet.Tables["HoaDon"].Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn này.", "Lỗi");
                    // Thay vì đóng ngay lập tức, hãy để người dùng đóng
                    // this.BeginInvoke(new Action(this.Close)); 
                    return;
                }

                DataRow headerRow = invoiceDataSet.Tables["HoaDon"].Rows[0];
                lblTitle.Text = $"CHI TIẾT HÓA ĐƠN ({_maHoaDon})";
                lblMaHD.Text = $"Mã HĐ: {headerRow["MaHD"]}";

                // Kiểm tra DBNull trước khi convert
                if (headerRow["NgayLap"] != DBNull.Value)
                    lblNgayLap.Text = $"Ngày Lập: {Convert.ToDateTime(headerRow["NgayLap"]):dd/MM/yyyy HH:mm}";

                lblKhachHang.Text = $"Khách Hàng: {headerRow["TenKH"]}";
                lblDiaChi.Text = $"Địa chỉ: {headerRow["DiaChi"]}";
                lblNhanVien.Text = $"Nhân viên bán: {headerRow["TenNV"]}";

                if (headerRow["TongTien"] != DBNull.Value)
                    lblTongTien.Text = $"TỔNG TIỀN: {Convert.ToDecimal(headerRow["TongTien"]):N0} VNĐ";

                dgvChiTietHoaDon.DataSource = invoiceDataSet.Tables["ChiTiet"];
                SetupDGVColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDGVColumns()
        {
            if (dgvChiTietHoaDon.Columns.Count > 0)
            {
                dgvChiTietHoaDon.Columns[0].HeaderText = "Tên Sản Phẩm";
                dgvChiTietHoaDon.Columns[1].HeaderText = "Số Lượng";
                dgvChiTietHoaDon.Columns[2].HeaderText = "Đơn Giá Bán";
                dgvChiTietHoaDon.Columns[3].HeaderText = "Thành Tiền";

                dgvChiTietHoaDon.Columns[2].DefaultCellStyle.Format = "N0";
                dgvChiTietHoaDon.Columns[3].DefaultCellStyle.Format = "N0";

                dgvChiTietHoaDon.AutoResizeColumns();
            }
        }

        private void ExportToExcel()
        {
            if (invoiceDataSet == null || invoiceDataSet.Tables["HoaDon"].Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            sfd.FileName = $"ChiTietHoaDon_{_maHoaDon}_{DateTime.Now:yyyyMMdd}.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable dtHeader = invoiceDataSet.Tables["HoaDon"];
                    DataTable dtDetails = invoiceDataSet.Tables["ChiTiet"];

                    using (ExcelPackage package = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("HoaDonChiTiet");

                        worksheet.Cells["A1"].Value = "HÓA ĐƠN BÁN HÀNG ĐIỆN THOẠI";
                        worksheet.Cells["A1:C1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;

                        worksheet.Cells["A3"].Value = "Mã HĐ:";
                        worksheet.Cells["B3"].Value = dtHeader.Rows[0]["MaHD"].ToString();
                        // ... (Code export giữ nguyên) ...

                        // SỬA LỖI CS0103: Dùng System.IO.File
                        System.IO.File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());
                    }

                    MessageBox.Show($"Xuất file Excel thành công! \nĐã lưu tại: {sfd.FileName}", "Thành công");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xuất file Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InitializeLayout()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Padding = new Padding(10);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(800, 600);

            tblLayoutMain = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = new Padding(0) };
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 160));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            this.Controls.Add(tblLayoutMain);

            lblTitle = new MaterialLabel { Text = "CHI TIẾT HÓA ĐƠN", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(48, 63, 159), Anchor = AnchorStyles.Left | AnchorStyles.Right, TextAlign = ContentAlignment.MiddleCenter };
            tblLayoutMain.Controls.Add(lblTitle, 0, 0);

            cardHeader = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 10), Padding = new Padding(10), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardHeader, 0, 1);
            var tblHeader = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4 };
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            lblMaHD = CreateMaterialLabel("Mã HĐ: N/A", true);
            lblNgayLap = CreateMaterialLabel("Ngày Lập: N/A", false);
            lblKhachHang = CreateMaterialLabel("Khách Hàng: N/A", true);
            lblDiaChi = CreateMaterialLabel("Địa chỉ: N/A", false);
            lblNhanVien = CreateMaterialLabel("Nhân viên bán: N/A", false);
            lblTongTien = CreateMaterialLabel("TỔNG TIỀN: 0 VNĐ", true);
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            tblHeader.Controls.Add(lblMaHD, 0, 0); tblHeader.Controls.Add(lblKhachHang, 1, 0);
            tblHeader.Controls.Add(lblNgayLap, 0, 1); tblHeader.Controls.Add(lblDiaChi, 1, 1);
            tblHeader.Controls.Add(lblNhanVien, 0, 2); tblHeader.Controls.Add(lblTongTien, 1, 3);
            cardHeader.Controls.Add(tblHeader);

            cardDetails = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 10), Padding = new Padding(5), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardDetails, 0, 2);
            dgvChiTietHoaDon = CreateDataGridView(); // Sử dụng hàm tiện ích
            cardDetails.Controls.Add(dgvChiTietHoaDon);

            var pnlButtons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btnDong = CreateActionButton("ĐÓNG", Primary.Grey500, 100);
            btnIn = CreateActionButton("XUẤT EXCEL", Primary.Green500, 150);
            btnDong.Click += (s, e) => this.Close();
            btnIn.Click += (s, e) => ExportToExcel();
            pnlButtons.Controls.Add(btnDong); pnlButtons.Controls.Add(btnIn);
            tblLayoutMain.Controls.Add(pnlButtons, 0, 3);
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
                BackgroundColor = Color.White,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(48, 63, 159), ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold) },
            };
        }

        private MaterialButton CreateActionButton(string text, Primary primaryColor, int width)
        {
            var btn = new MaterialButton
            {
                Text = text,
                Width = width,
                Height = 35,
                Margin = new Padding(5, 5, 0, 5),
                Type = MaterialButton.MaterialButtonType.Contained,
                UseAccentColor = (primaryColor == Primary.Grey500)
            };
            return btn;
        }

        private MaterialLabel CreateMaterialLabel(string text, bool bold = false)
        {
            return new MaterialLabel
            {
                Text = text,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = bold ? Color.FromArgb(48, 63, 159) : Color.Black,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(5, 5, 5, 5)
            };
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "frmChiTietHoaDon";
            this.Load += new System.EventHandler(this.frmChiTietHoaDon_Load);
            this.ResumeLayout(false);
        }
    }
}