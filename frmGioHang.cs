using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Models;
using QuanLyBanDienThoai.Utils;
using System.Linq;
using MaterialSkin;
using MaterialSkin.Controls;
using System.Collections.Generic;
using System.Data;
using System.IO;
using OfficeOpenXml;
using System.ComponentModel;
using QuanLyBanDienThoai.Forms;

namespace QuanLyBanDienThoai.Forms
{
    public partial class frmGioHang : MaterialForm
    {
        private MaterialListView dgvGioHang;
        // Thêm các controls cho thông tin người nhận và phương thức thanh toán
        private MaterialTextBox2 txtTenNguoiNhan, txtSDT, txtDiaChi;
        private MaterialRadioButton rdoThanhToanKhiNhan, rdoChuyenKhoan;

        private MaterialButton btnXoaSP, btnFinalCheckout, btnTiepTucMuaHang, btnInHoaDon, btnThanhToanVnPay;
        private MaterialLabel lblTongTien;
        private MaterialCard cardSummary, cardReceiver, cardPayment;

        private DataAccess dataAccess;
        private HoaDon currentCart;

        public frmGioHang()
        {
            if (SessionManager.CurrentUser == null)
            {
                MessageBox.Show("Lỗi phiên nhập. Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            dataAccess = new DataAccess();
            InitializeCustomComponents();
            LoadGioHang();
            // Cập nhật Visibility sau khi load
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Giỏ Hàng Của Bạn";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            int formWidth = this.ClientSize.Width;

            // --- Cấu trúc chính: 2 Cột ---
            var tblMainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(15) };
            tblMainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60)); // Giỏ hàng chi tiết (Trái)
            tblMainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40)); // Thanh toán/Nhận hàng (Phải)

            this.Controls.Add(tblMainLayout);

            // --- CỘT TRÁI: DGV GIỎ HÀNG ---
            var pnlLeft = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            pnlLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            pnlLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            pnlLeft.Controls.Add(new MaterialLabel
            {
                Text = "CHI TIẾT ĐƠN HÀNG",
                FontType = MaterialSkinManager.fontType.H6,
                HighEmphasis = true,
                AutoSize = true
            }, 0, 0);

            dgvGioHang = CreateListView();
            pnlLeft.Controls.Add(dgvGioHang, 0, 1);
            tblMainLayout.Controls.Add(pnlLeft, 0, 0);

            // --- CỘT PHẢI: THÔNG TIN NGƯỜI NHẬN & THANH TOÁN ---
            var tblRight = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4 };
            // FIX: Đảm bảo đủ không gian cho 3 inputs (3*48 + tiêu đề 30 + padding)
            tblRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
            tblRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 180)); // Tổng tiền & Buttons 
            tblRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); // Phương thức TT
            tblRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Giữ chỗ

            // --- 1. THÔNG TIN NGƯỜI NHẬN (cardReceiver) ---
            cardReceiver = new MaterialCard { Dock = DockStyle.Fill, Padding = new Padding(10), Margin = new Padding(0, 0, 0, 10) };
            var lblReceiverTitle = CreateMaterialLabel("THÔNG TIN NGƯỜI NHẬN", true);
            lblReceiverTitle.ForeColor = Color.FromArgb(48, 63, 159);

            var tblReceiverInputs = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4 };
            tblReceiverInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            tblReceiverInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            tblReceiverInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            tblReceiverInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            tblReceiverInputs.Controls.Add(lblReceiverTitle, 0, 0);
            txtTenNguoiNhan = CreateTextBox2("Tên người nhận");
            txtSDT = CreateTextBox2("Số điện thoại");
            txtDiaChi = CreateTextBox2("Địa chỉ nhận hàng"); // ĐÃ FIX: Giờ đủ không gian

            tblReceiverInputs.Controls.Add(txtTenNguoiNhan, 0, 1);
            tblReceiverInputs.Controls.Add(txtSDT, 0, 2);
            tblReceiverInputs.Controls.Add(txtDiaChi, 0, 3);
            cardReceiver.Controls.Add(tblReceiverInputs);
            tblRight.Controls.Add(cardReceiver, 0, 0);

            // --- 2. TỔNG TIỀN & NÚT TT CHÍNH (cardSummary) ---
            cardSummary = new MaterialCard { Dock = DockStyle.Fill, Padding = new Padding(15), Margin = new Padding(0, 0, 0, 10) };
            lblTongTien = CreateMaterialLabel("Tổng tiền: 0 VNĐ", true);
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // Nút Thanh toán Chính (Duy nhất)
            btnFinalCheckout = CreateActionButton("XÁC NHẬN ĐẶT HÀNG", Primary.Indigo500, 250); // Đổi tên nút thành FinalCheckout
            btnFinalCheckout.Click += BtnFinalCheckout_Click;

            // Nút VNPAY (Ẩn/Hiện bằng logic)
            btnThanhToanVnPay = CreateActionButton("THANH TOÁN VNPAY", Primary.Pink200, 250);
            btnThanhToanVnPay.Visible = false; // Mặc định ẩn
            btnThanhToanVnPay.Click += BtnFinalCheckout_Click;

            // Nút phụ trợ (Xuất/Xóa)
            btnInHoaDon = CreateActionButton("XUẤT EXCEL", Primary.Grey500, 150);
            btnInHoaDon.Click += btnInHoaDon_Click;
            btnXoaSP = CreateActionButton("XÓA SẢN PHẨM", Primary.Red500, 150);
            btnXoaSP.Click += btnXoaSP_Click;

            var flowAuxButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0),
                Margin = new Padding(0),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            flowAuxButtons.Controls.Add(btnXoaSP); // Nút Xóa
            flowAuxButtons.Controls.Add(btnInHoaDon); // Nút Xuất Excel

            // Tối ưu lại cấu trúc tổng kết
            var tblFullSummary = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 2 };
            tblFullSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblFullSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblFullSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); // Tổng tiền
            tblFullSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 45)); // Nút TT chính / Phụ trợ

            // Hàng 1: Tổng tiền & Nút thanh toán
            tblFullSummary.Controls.Add(lblTongTien, 0, 0);
            tblFullSummary.Controls.Add(btnFinalCheckout, 1, 0);
            tblFullSummary.Controls.Add(btnThanhToanVnPay, 1, 0); // VNPAY nằm cùng vị trí với COD

            // Hàng 2: Các nút phụ trợ
            tblFullSummary.Controls.Add(flowAuxButtons, 0, 1);
            tblFullSummary.SetColumnSpan(flowAuxButtons, 2);

            cardSummary.Controls.Add(tblFullSummary);
            tblRight.Controls.Add(cardSummary, 0, 1);


            // --- 3. PHƯƠNG THỨC THANH TOÁN (Radio Buttons - CHỈ CÒN COD) ---
            cardPayment = new MaterialCard { Dock = DockStyle.Fill, Padding = new Padding(10) };
            rdoThanhToanKhiNhan = CreateRadioButton("Thanh toán khi nhận hàng (COD)");
            rdoChuyenKhoan = CreateRadioButton("Thanh toán VNPAY/Chuyển khoản");
            rdoThanhToanKhiNhan.Checked = true;

            // Thêm sự kiện khi Radio Button thay đổi
            rdoThanhToanKhiNhan.CheckedChanged += (s, e) => UpdatePaymentMethodVisibility();
            rdoChuyenKhoan.CheckedChanged += (s, e) => UpdatePaymentMethodVisibility();

            var tblPayment = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            tblPayment.Controls.Add(rdoThanhToanKhiNhan, 0, 0);
            tblPayment.Controls.Add(rdoChuyenKhoan, 0, 1);
            cardPayment.Controls.Add(tblPayment);
            tblRight.Controls.Add(cardPayment, 0, 2);

            tblMainLayout.Controls.Add(tblRight, 1, 0);

            // Tải thông tin người dùng lên form
            LoadUserInfoToForm();
        }

        /// <summary>
        /// Cập nhật trạng thái hiển thị của các nút thanh toán dựa trên lựa chọn Radio Button.
        /// </summary>
        private void UpdatePaymentMethodVisibility()
        {
            if (btnFinalCheckout == null || btnThanhToanVnPay == null) return;

            if (rdoThanhToanKhiNhan.Checked)
            {
                btnFinalCheckout.Text = "XÁC NHẬN ĐẶT HÀNG (COD)";
                btnFinalCheckout.Visible = true;
                btnThanhToanVnPay.Visible = false;
            }
            else if (rdoChuyenKhoan.Checked)
            {
                btnFinalCheckout.Text = "THANH TOÁN VNPAY";
                btnFinalCheckout.Visible = false;
                btnThanhToanVnPay.Visible = true; // HIỆN NÚT VNPAY RỜI
            }
        }


        private void LoadUserInfoToForm()
        {
            if (SessionManager.CurrentUser != null)
            {
                txtTenNguoiNhan.Text = SessionManager.CurrentUser.TenKH;
                txtSDT.Text = SessionManager.CurrentUser.SDT;
                txtDiaChi.Text = SessionManager.CurrentUser.DiaChi;
            }
        }

        #region Data Logic (CRUD và Load)

        private MaterialListView CreateListView()
        {
            var lv = new MaterialListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                HideSelection = false,
                MouseState = MouseState.HOVER,
                GridLines = true
            };
            lv.Columns.Add("Tên Điện Thoại", 250);
            lv.Columns.Add("Mã CTHD", 0);
            lv.Columns.Add("Số lượng", 100, HorizontalAlignment.Right);
            lv.Columns.Add("Đơn giá", 150, HorizontalAlignment.Right);
            lv.Columns.Add("Thành tiền", 150, HorizontalAlignment.Right);
            lv.SelectedIndexChanged += (s, e) => {
                btnXoaSP.Enabled = lv.SelectedItems.Count > 0;
            };
            return lv;
        }

        private MaterialTextBox2 CreateTextBox2(string hint)
        {
            // Sửa lỗi hiển thị: Chiều cao MaterialTextBox2 đã được tối ưu
            return new MaterialTextBox2 { Hint = hint, Dock = DockStyle.Fill, Margin = new Padding(5), Height = 48 };
        }

        private MaterialRadioButton CreateRadioButton(string text)
        {
            return new MaterialRadioButton { Text = text, AutoSize = true, Margin = new Padding(5, 5, 5, 5) };
        }

        private MaterialLabel CreateMaterialLabel(string text, bool bold)
        {
            return new MaterialLabel
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, bold ? FontStyle.Bold : FontStyle.Regular),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(5)
            };
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmGioHang
            // 
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Name = "frmGioHang";
            this.Load += new System.EventHandler(this.frmGioHang_Load_1);
            this.ResumeLayout(false);

        }

        private void frmGioHang_Load_1(object sender, EventArgs e)
        {

        }

        private MaterialButton CreateActionButton(string text, Primary primaryColor, int width)
        {
            bool useAccent = (primaryColor == Primary.Pink200);
            return new MaterialButton { Text = text, Width = width, Height = 40, Margin = new Padding(5), Type = MaterialButton.MaterialButtonType.Contained, UseAccentColor = useAccent };
        }

        #endregion

        #region Checkout Logic

        private void BtnFinalCheckout_Click(object sender, EventArgs e)
        {
            // Kiểm tra an toàn
            if (currentCart == null || currentCart.TongTien <= 0)
            {
                MessageBox.Show("Giỏ hàng trống hoặc tổng tiền không hợp lệ. Vui lòng thêm sản phẩm.", "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateCheckoutInputs()) return;

            string paymentMethod = rdoChuyenKhoan.Checked ? "VNPAY" : "COD";

            // Mở form Checkout Final để xác nhận và thực hiện thanh toán
            OpenCheckoutFinalForm(paymentMethod);
        }

        private void OpenCheckoutFinalForm(string paymentMethod)
        {
            try
            {
                // 1. Cập nhật thông tin khách hàng (SDT/Địa chỉ) trước khi mở form mới
                UpdateCustomerInfo();

                // 2. Mở form thanh toán cuối cùng (frmCheckoutFinal)
                frmCheckoutFinal frm = new frmCheckoutFinal(currentCart, SessionManager.CurrentUser, paymentMethod);

                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    // Nếu form Checkout Final trả về OK (Thanh toán thành công)
                    LoadGioHang(); // Tải lại giỏ hàng (sẽ trống)

                    // Kích hoạt nút In/Xuất Excel cho đơn hàng vừa thanh toán
                    btnInHoaDon.Enabled = true;
                    btnFinalCheckout.Enabled = false;
                    btnThanhToanVnPay.Visible = false; // Đảm bảo nút VNPAY cũng bị ẩn sau khi thanh toán
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form Thanh toán: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool ValidateCheckoutInputs()
        {
            if (dgvGioHang.Items.Count == 0)
            {
                MessageBox.Show("Giỏ hàng của bạn đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenNguoiNhan.Text) || string.IsNullOrWhiteSpace(txtSDT.Text) || string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin người nhận: Tên, SĐT, Địa chỉ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void UpdateCustomerInfo()
        {
            // Cập nhật thông tin nhận hàng vào database KhachHang (SDT, Địa chỉ)
            KhachHang updatedUser = new KhachHang
            {
                MaKH = SessionManager.CurrentUser.MaKH,
                TenKH = txtTenNguoiNhan.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                Email = SessionManager.CurrentUser.Email,
                MatKhau = SessionManager.CurrentUser.MatKhau
            };
            dataAccess.UpdateKhachHang(updatedUser);
            SessionManager.UpdateCurrentUser(updatedUser);
        }

        #endregion

        #region Giữ lại các hàm cũ để form đầy đủ
        private void LoadGioHang()
        {
            try
            {
                string maKH = SessionManager.CurrentUser.MaKH;

                // --- BƯỚC 1: ĐẢM BẢO GIỎ HÀNG TỒN TẠI HOẶC ĐƯỢC TẠO ---
                string maHD = dataAccess.GetOrCreateCart(maKH);

                // BƯỚC 2: Dùng MaHD đã có để tải lại đối tượng HoaDon hoàn chỉnh
                currentCart = dataAccess.GetCart(maKH);
                // -------------------------------------------------------------

                dgvGioHang.Items.Clear();

                // BƯỚC 3: KIỂM TRA NULL AN TOÀN TRƯỚC KHI TRUY CẬP currentCart
                if (currentCart == null)
                {
                    lblTongTien.Text = "Tổng tiền: 0 VNĐ";
                    btnFinalCheckout.Enabled = false;
                    btnInHoaDon.Enabled = false;
                    return;
                }

                var listChiTiet = dataAccess.GetChiTietHoaDons(currentCart.MaHD);

                if (listChiTiet == null || !listChiTiet.Any())
                {
                    currentCart.TongTien = 0;
                }

                foreach (var cthd in listChiTiet)
                {
                    ListViewItem item = new ListViewItem(cthd.TenDT);
                    item.SubItems.Add(cthd.MaCTHD);
                    item.SubItems.Add(cthd.SoLuong.ToString());
                    item.SubItems.Add(cthd.DonGiaBan.ToString("N0"));
                    item.SubItems.Add(cthd.ThanhTien.ToString("N0"));
                    item.Tag = cthd;
                    dgvGioHang.Items.Add(item);
                }

                lblTongTien.Text = $"Tổng tiền: {currentCart.TongTien:N0} VNĐ";
                btnFinalCheckout.Enabled = currentCart.TongTien > 0;

                btnXoaSP.Enabled = dgvGioHang.Items.Count > 0;
                btnInHoaDon.Enabled = false;

                // Cập nhật lại visibility sau khi load
                UpdatePaymentMethodVisibility();
            }
            catch (Exception ex)
            {
                // Thông báo lỗi chi tiết
                MessageBox.Show("LỖI KHI TẢI GIỎ HÀNG (DB LỖI): " + ex.Message, "Lỗi Nghiêm Trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.SelectedItems.Count == 0) return;

            var selectedItem = dgvGioHang.SelectedItems[0];
            var cthd = (ChiTietHoaDon)selectedItem.Tag;

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm {cthd.TenDT} khỏi giỏ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    dataAccess.DeleteChiTietHoaDon(cthd.MaCTHD, cthd.MaHD, cthd.MaDT, cthd.SoLuong);
                    LoadGioHang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (currentCart == null || string.IsNullOrEmpty(currentCart.MaHD)) return;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
            sfd.FileName = $"HoaDon_{currentCart.MaHD}_{DateTime.Now:yyyyMMdd}.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataSet ds = dataAccess.GetHoaDonChiTietVaKhachHang(currentCart.MaHD);
                    DataTable dtHeader = ds.Tables["HoaDon"];
                    DataTable dtDetails = ds.Tables["ChiTiet"];

                    using (ExcelPackage package = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("HoaDonChiTiet");

                        worksheet.Cells["A1"].Value = "HÓA ĐƠN BÁN HÀNG ĐIỆN THOẠI";
                        worksheet.Cells["A1:C1"].Merge = true;
                        worksheet.Cells["A1"].Style.Font.Size = 16;
                        worksheet.Cells["A1"].Style.Font.Bold = true;

                        worksheet.Cells["A3"].Value = "Mã HĐ:";
                        worksheet.Cells["B3"].Value = dtHeader.Rows[0]["MaHD"].ToString();
                        worksheet.Cells["A4"].Value = "Ngày lập:";
                        worksheet.Cells["B4"].Value = Convert.ToDateTime(dtHeader.Rows[0]["NgayLap"]).ToString("dd/MM/yyyy HH:mm");
                        worksheet.Cells["A5"].Value = "Khách hàng:";
                        worksheet.Cells["B5"].Value = dtHeader.Rows[0]["TenKH"].ToString();
                        worksheet.Cells["A6"].Value = "SĐT:";
                        worksheet.Cells["B6"].Value = dtHeader.Rows[0]["SDT"].ToString();

                        worksheet.Cells["A8"].LoadFromDataTable(dtDetails, PrintHeaders: true);

                        worksheet.Column(4).Style.Numberformat.Format = "#,##0";
                        worksheet.Column(5).Style.Numberformat.Format = "#,##0";

                        int lastRow = 8 + dtDetails.Rows.Count;
                        worksheet.Cells[lastRow + 2, 4].Value = "TỔNG CỘNG:";
                        worksheet.Cells[lastRow + 2, 5].Value = Convert.ToDecimal(dtHeader.Rows[0]["TongTien"]);
                        worksheet.Cells[lastRow + 2, 5].Style.Font.Bold = true;
                        worksheet.Cells[lastRow + 2, 5].Style.Numberformat.Format = "#,##0 VNĐ";

                        File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());
                    }

                    MessageBox.Show($"Xuất file Excel thành công! \nĐã lưu tại: {sfd.FileName}", "Thành công");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xuất file Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion

        private void frmGioHang_Load(object sender, EventArgs e) { }
    }
}