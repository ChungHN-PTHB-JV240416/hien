using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using QuanLyBanDienThoai.Models;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Utils;
using System.IO; // ĐÃ FIX
using OfficeOpenXml;
using System.Data;

namespace QuanLyBanDienThoai.Forms
{
    public class frmCheckoutFinal : MaterialForm
    {
        private HoaDon _hoaDon;
        private KhachHang _currentUser;
        private string _paymentMethod;
        private DataAccess _dataAccess;
        private MaterialLabel lblInfo, lblTotal;
        private MaterialButton btnConfirm, btnCancel;

        // CONSTRUCTOR ĐÃ FIX: 3 Tham số
        public frmCheckoutFinal(HoaDon hoaDon, KhachHang user, string paymentMethod)
        {
            _hoaDon = hoaDon;
            _currentUser = user;
            _paymentMethod = paymentMethod;
            _dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmCheckoutFinal
            // 
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Name = "frmCheckoutFinal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmCheckoutFinal_Load);
            this.ResumeLayout(false);

        }

        private void InitializeLayout()
        {
            this.Text = "Xác nhận Thanh toán";

            var pnlMain = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(30), RowCount = 4 };
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            pnlMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));

            lblTotal = new MaterialLabel
            {
                Text = $"TỔNG TIỀN: {_hoaDon.TongTien:N0} VNĐ",
                FontType = MaterialSkinManager.fontType.H4,
                AutoSize = true,
                ForeColor = Color.Red
            };
            pnlMain.Controls.Add(lblTotal, 0, 0);

            lblInfo = new MaterialLabel
            {
                Text = $"NGƯỜI NHẬN:\n{_currentUser.TenKH}\n\nSỐ ĐIỆN THOẠI:\n{_currentUser.SDT}\n\nĐỊA CHỈ:\n{_currentUser.DiaChi}\n\nPHƯƠNG THỨC:\n{_paymentMethod}",
                AutoSize = true,
                Font = new Font("Segoe UI", 12F),
                Dock = DockStyle.Top,
                MaximumSize = new Size(900, 0)
            };
            pnlMain.Controls.Add(lblInfo, 0, 1);

            var pnlBtn = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Height = 60 };
            btnConfirm = new MaterialButton { Text = "ĐẶT HÀNG NGAY", Type = MaterialButton.MaterialButtonType.Contained, Width = 200, Height = 50 };
            btnConfirm.Click += (s, e) => {
                try
                {
                    _dataAccess.Checkout(_hoaDon.MaHD, _currentUser.MaKH); // HÀM NÀY ĐÃ CÓ
                    MessageBox.Show("Đặt hàng thành công!");
                    this.DialogResult = DialogResult.OK;
                    AskToExportExcel();
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            };

            btnCancel = new MaterialButton { Text = "HỦY", Type = MaterialButton.MaterialButtonType.Outlined, Width = 100, Height = 50 };
            btnCancel.Click += (s, e) => this.Close();

            pnlBtn.Controls.Add(btnConfirm);
            pnlBtn.Controls.Add(btnCancel);
            pnlMain.Controls.Add(pnlBtn, 0, 2);

            this.Controls.Add(pnlMain);
        }

        private void frmCheckoutFinal_Load(object sender, EventArgs e)
        {

        }

        private void AskToExportExcel()
        {
            if (MessageBox.Show("Bạn có muốn xuất hóa đơn ra file Excel không?", "Xuất Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ExportToExcel();
            }
        }

        private void ExportToExcel()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            sfd.FileName = $"HoaDon_{_hoaDon.MaHD}.xlsx";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataSet ds = _dataAccess.GetHoaDonChiTietVaKhachHang(_hoaDon.MaHD); // HÀM NÀY ĐÃ CÓ
                    using (ExcelPackage package = new ExcelPackage())
                    {
                        ExcelWorksheet ws = package.Workbook.Worksheets.Add("HoaDon");
                        ws.Cells["A1"].Value = "HÓA ĐƠN BÁN HÀNG";
                        ws.Cells["A3"].Value = $"Mã HĐ: {_hoaDon.MaHD}";
                        ws.Cells["A4"].Value = $"Khách hàng: {_currentUser.TenKH}";
                        ws.Cells["A6"].LoadFromDataTable(ds.Tables["ChiTiet"], true);
                        File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());
                    }
                    MessageBox.Show("Xuất file thành công!");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
            }
        }
    }
}