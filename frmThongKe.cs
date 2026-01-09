using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting; // BẮT BUỘC CẦN REFERENCE

namespace QuanLyBanDienThoai.Forms.Admin
{
    public partial class frmThongKe : Form
    {
        private MaterialLabel lblTitle;
        private TableLayoutPanel tblLayoutMain;
        private MaterialCard cardFilters;
        private MaterialCard cardChart;
        private Chart chartBaoCao;
        private DataGridView dgvBaoCao;

        private MaterialComboBox cmbLoaiBaoCao;
        private MaterialButton btnXemBaoCao;
        private MaterialTextBox txtNam;

        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;

        private DataAccess dataAccess;

        public frmThongKe()
        {
            dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout();
            this.Text = "Thống Kê Báo Cáo";

            // Thiết lập mặc định: Báo cáo theo tháng hiện tại
            cmbLoaiBaoCao.SelectedIndex = 1; // 1 = Báo cáo theo Tháng
            txtNam.Text = DateTime.Now.Year.ToString();

            ExecuteReport(); // Chạy báo cáo mặc định khi load form
        }

        private void InitializeLayout()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Padding = new Padding(15);

            // ==================== LAYOUT CHÍNH (3 Hàng) ====================
            tblLayoutMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
            };
            // FIX: Tăng chiều cao Hàng 1 (Filter) lên 100px để tránh cắt xén input
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); // ĐÃ TĂNG RỘNG HƠN
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(tblLayoutMain);

            // --- 1. Tiêu đề ---
            lblTitle = new MaterialLabel
            {
                Text = "THỐNG KÊ BÁO CÁO LỢI NHUẬN",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold), // GIẢM CỠ CHỮ
                ForeColor = Color.FromArgb(48, 63, 159),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                TextAlign = ContentAlignment.MiddleCenter // CĂN GIỮA
            };
            tblLayoutMain.Controls.Add(lblTitle, 0, 0);

            // --- 2. Bộ Lọc (Filters) ---
            cardFilters = new MaterialCard { Dock = DockStyle.Fill, Padding = new Padding(10), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardFilters, 0, 1);

            var flowFilter = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            cardFilters.Controls.Add(flowFilter);

            // TĂNG GẤP ĐÔI: 200px -> 400px
            cmbLoaiBaoCao = CreateMaterialComboBox("Loại báo cáo", 400);
            cmbLoaiBaoCao.Items.AddRange(new object[] { "Báo cáo theo Ngày", "Báo cáo theo Tháng", "Báo cáo theo Năm" });
            cmbLoaiBaoCao.SelectedIndexChanged += (s, e) => UpdateFilterInputs();
            flowFilter.Controls.Add(cmbLoaiBaoCao);

            // TĂNG GẤP ĐÔI: 200px -> 400px
            dtpTuNgay = CreateDateTimePicker(400);
            dtpDenNgay = CreateDateTimePicker(400);
            // TĂNG GẤP ĐÔI: 120px -> 240px
            txtNam = CreateMaterialTextBox("Nhập Năm (VD: 2025)", false, 48);
            txtNam.Width = 240;

            btnXemBaoCao = CreateActionButton("XEM BÁO CÁO", Primary.Indigo500, 150);
            btnXemBaoCao.Click += (s, e) => ExecuteReport();

            // Thêm các controls vào Flow Layout
            flowFilter.Controls.Add(dtpTuNgay);
            flowFilter.Controls.Add(dtpDenNgay);
            flowFilter.Controls.Add(txtNam);
            flowFilter.Controls.Add(btnXemBaoCao);

            // --- 3. Khu vực Biểu đồ/Data ---
            cardChart = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 10, 0, 0), Padding = new Padding(5), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardChart, 0, 2);

            // TẠO CONTAINER CHO BIỂU ĐỒ VÀ DATA GRID VIEW
            var tblChartData = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0) };
            tblChartData.RowStyles.Add(new RowStyle(SizeType.Percent, 70)); // Biểu đồ
            tblChartData.RowStyles.Add(new RowStyle(SizeType.Percent, 30)); // Dữ liệu thô (DGV)
            cardChart.Controls.Add(tblChartData);

            // KHU VỰC 3.1: BIỂU ĐỒ
            chartBaoCao = CreateChartControl();
            tblChartData.Controls.Add(chartBaoCao, 0, 0);

            // KHU VỰC 3.2: DGV (Dữ liệu chi tiết)
            dgvBaoCao = CreateDataGridView();
            tblChartData.Controls.Add(dgvBaoCao, 0, 1);

            UpdateFilterInputs();
        }

        // --- LOGIC XỬ LÝ BIỂU ĐỒ ---
        private Chart CreateChartControl()
        {
            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                // Chuyển sang Palette sáng, chuyên nghiệp
                Palette = ChartColorPalette.Excel,
                Text = "Báo cáo Doanh thu & Lợi nhuận",
                BorderlineDashStyle = ChartDashStyle.Solid,
                BorderlineColor = Color.LightGray
            };

            // Thêm khu vực biểu đồ (Chart Area)
            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "Thời Gian";
            chartArea.AxisY.Title = "Giá trị (VNĐ)";
            chartArea.AxisY.LabelStyle.Format = "N0"; // Định dạng tiền tệ
            chart.ChartAreas.Add(chartArea);

            chart.Series.Clear();

            // Biểu đồ Cột: Doanh Thu
            Series seriesDoanhThu = new Series("Doanh Thu")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(70, 80, 120),
                IsValueShownAsLabel = false,
                YValueType = ChartValueType.Double
            };
            chart.Series.Add(seriesDoanhThu);

            // Biểu đồ Cột: Chi Phí (Vốn)
            Series seriesChiPhi = new Series("Chi Phí (Vốn)")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(255, 160, 0), // Màu cam Amber
                IsValueShownAsLabel = false,
                YValueType = ChartValueType.Double
            };
            chart.Series.Add(seriesChiPhi);

            // Biểu đồ Đường: Lợi Nhuận
            Series seriesLoiNhuan = new Series("Lợi Nhuận")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Red,
                BorderWidth = 4,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 7,
                IsValueShownAsLabel = true,
                YValueType = ChartValueType.Double
            };
            chart.Series.Add(seriesLoiNhuan);


            return chart;
        }

        private void DrawChart(List<BaoCaoLoiNhuan> data)
        {
            // Reset Chart
            chartBaoCao.Series["Doanh Thu"].Points.Clear();
            chartBaoCao.Series["Chi Phí (Vốn)"].Points.Clear();
            chartBaoCao.Series["Lợi Nhuận"].Points.Clear();

            if (data == null || !data.Any())
            {
                chartBaoCao.Titles.Clear();
                chartBaoCao.Titles.Add("Không có dữ liệu hiển thị");
                return;
            }

            chartBaoCao.Titles.Clear();
            chartBaoCao.Titles.Add($"Báo cáo Lợi Nhuận theo {cmbLoaiBaoCao.SelectedItem}");

            // Thêm dữ liệu vào Series
            foreach (var item in data)
            {
                chartBaoCao.Series["Doanh Thu"].Points.AddXY(item.ThoiGian, item.DoanhThu);
                chartBaoCao.Series["Chi Phí (Vốn)"].Points.AddXY(item.ThoiGian, item.ChiPhi);
                chartBaoCao.Series["Lợi Nhuận"].Points.AddXY(item.ThoiGian, item.LoiNhuan);
            }
        }

        // --- LOGIC XỬ LÝ BỘ LỌC ---
        private void UpdateFilterInputs()
        {
            dtpTuNgay.Visible = false;
            dtpDenNgay.Visible = false;
            txtNam.Visible = false;

            if (cmbLoaiBaoCao.SelectedIndex == 0) // Theo Ngày
            {
                dtpTuNgay.Visible = true;
                dtpDenNgay.Visible = true;
            }
            else if (cmbLoaiBaoCao.SelectedIndex == 1) // Theo Tháng
            {
                txtNam.Text = DateTime.Now.Year.ToString();
                txtNam.Visible = true;
            }
            // Theo Năm: không cần input thêm
        }

        // --- LOGIC THỰC THI BÁO CÁO ---
        private void ExecuteReport()
        {
            try
            {
                List<BaoCaoLoiNhuan> reportData = null;
                int selectedIndex = cmbLoaiBaoCao.SelectedIndex;

                if (selectedIndex == 0) // Theo Ngày
                {
                    reportData = dataAccess.GetBaoCaoTheoNgay(dtpTuNgay.Value, dtpDenNgay.Value);
                }
                else if (selectedIndex == 1) // Theo Tháng
                {
                    if (!int.TryParse(txtNam.Text, out int nam) || nam <= 0)
                    {
                        MessageBox.Show("Vui lòng nhập năm hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    reportData = dataAccess.GetBaoCaoTheoThang(nam);
                }
                else if (selectedIndex == 2) // Theo Năm
                {
                    reportData = dataAccess.GetBaoCaoTheoNam();
                }

                DisplayReportData(reportData);
                DrawChart(reportData); // VẼ BIỂU ĐỒ
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chạy báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayReportData(List<BaoCaoLoiNhuan> data)
        {
            dgvBaoCao.DataSource = null;

            if (data == null || !data.Any())
            {
                SetupReportDGVColumns();
                return;
            }

            var displayList = data.Select(r => new
            {
                ThoiGian = r.ThoiGian,
                DoanhThu = r.DoanhThu.ToString("N0") + " VNĐ",
                ChiPhi = r.ChiPhi.ToString("N0") + " VNĐ",
                LoiNhuan = r.LoiNhuan.ToString("N0") + " VNĐ"
            }).ToList();

            dgvBaoCao.DataSource = displayList;
            SetupReportDGVColumns();
        }

        private void SetupReportDGVColumns()
        {
            if (dgvBaoCao.Columns.Count > 0)
            {
                dgvBaoCao.Columns[0].HeaderText = "Thời Gian";
                dgvBaoCao.Columns[1].HeaderText = "Doanh Thu";
                dgvBaoCao.Columns[2].HeaderText = "Chi Phí (Vốn)";
                dgvBaoCao.Columns[3].HeaderText = "Lợi Nhuận";
                dgvBaoCao.AutoResizeColumns();
            }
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
        private MaterialComboBox CreateMaterialComboBox(string hint, int width)
        {
            var cmb = new MaterialComboBox { Hint = hint, Width = width, Height = 48, Margin = new Padding(5) };
            return cmb;
        }
        private MaterialTextBox CreateMaterialTextBox(string hint, bool readOnly, int height)
        {
            return new MaterialTextBox { Hint = hint, Dock = DockStyle.Fill, Height = height, Margin = new Padding(5), ReadOnly = readOnly };
        }
        private MaterialButton CreateActionButton(string text, Primary primaryColor, int width)
        {
            var btn = new MaterialButton { Text = text, Width = width, Height = 35, Margin = new Padding(5, 8, 5, 5), Type = MaterialButton.MaterialButtonType.Contained };
            return btn;
        }
        private DateTimePicker CreateDateTimePicker(int width = 150)
        {
            // FIX: Hàm tiện ích có thêm tham số width
            return new DateTimePicker { CustomFormat = "dd/MM/yyyy", Format = DateTimePickerFormat.Custom, Margin = new Padding(5), Width = width };
        }

        // --- DESIGNER CODE ---
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "frmThongKe";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
            this.ResumeLayout(false);
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
        }
    }
}