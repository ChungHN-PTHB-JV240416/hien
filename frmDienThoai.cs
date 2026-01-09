using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using QuanLyBanDienThoai.Models;
using QuanLyBanDienThoai.Data;

namespace QuanLyBanDienThoai.Forms.Admin
{
    public partial class frmDienThoai : Form
    {
        // Khai báo Controls được giữ lại để tương thích với code tay
        private MaterialLabel lblTitle;
        private TableLayoutPanel tblLayoutMain;
        private DataGridView dgvDienThoai;
        private MaterialTextBox txtTimKiem;
        private MaterialTextBox txtMaDT;
        private MaterialTextBox txtTenDT;
        private MaterialTextBox txtGiaNhap;
        private MaterialTextBox txtGiaBan;
        private MaterialTextBox txtSoLuong;
        private MaterialComboBox cmbHangSX;
        private PictureBox picHinhAnh;
        private MaterialButton btnChonAnh;
        private MaterialButton btnThem;
        private MaterialButton btnSua;
        private MaterialButton btnXoa;
        private MaterialButton btnTimKiem;
        private MaterialButton btnReset;

        private DataAccess dataAccess;
        private List<DienThoai> ProductList;
        private List<HangSanXuat> manufacturerList;
        private string currentImagePath = null; // Đường dẫn ảnh tạm thời (trên máy)

        public frmDienThoai()
        {
            dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout(); // Gọi InitializeLayout() trước LoadAllData nếu controls được tạo trong đó
            LoadAllData();
            this.Text = "Quản Lý Điện Thoại";
        }

        // Đảm bảo hàm này load Data và Setup ComboBox
        private void LoadAllData()
        {
            try
            {
                // 1. Tải dữ liệu Hãng SX cho ComboBox
                manufacturerList = dataAccess.GetHangSanXuats();
                cmbHangSX.Items.Clear();
                foreach (var hsx in manufacturerList)
                {
                    cmbHangSX.Items.Add(hsx.TenHangSX);
                }

                // 2. Tải dữ liệu Sản phẩm chính
                ProductList = dataAccess.GetDienThoais();
                LoadDataToDGV(ProductList);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ******************** (THAY THẾ TOÀN BỘ InitializeLayout() CŨ) ********************
        private void InitializeLayout()
        {
            this.BackColor = Color.WhiteSmoke;
            this.Padding = new Padding(5);

            // [Tạo và cấu hình controls theo code bạn gửi trước đó]
            tblLayoutMain = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = new Padding(0) };
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
            tblLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
            this.Controls.Add(tblLayoutMain);

            lblTitle = new MaterialLabel { Text = "QUẢN LÝ THÔNG TIN ĐIỆN THOẠI", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(48, 63, 159), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom, TextAlign = ContentAlignment.MiddleCenter };
            tblLayoutMain.Controls.Add(lblTitle, 0, 0);

            txtTimKiem = CreateMaterialTextBox("Nhập tên, mã hoặc hãng sản xuất để tìm kiếm...", false, 35);
            txtTimKiem.TextChanged += (s, e) => TimKiemSanPham();
            tblLayoutMain.Controls.Add(txtTimKiem, 0, 1);

            MaterialCard cardData = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 3), Padding = new Padding(3), BackColor = Color.White };
            tblLayoutMain.Controls.Add(cardData, 0, 2);

            dgvDienThoai = CreateDataGridView();
            dgvDienThoai.SelectionChanged += (s, e) => LoadSelectedProductToInput();
            cardData.Controls.Add(dgvDienThoai);

            var tblLayoutBottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            tblLayoutBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblLayoutBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tblLayoutBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tblLayoutMain.Controls.Add(tblLayoutBottom, 0, 3);

            MaterialCard cardInput = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 3, 0), Padding = new Padding(5), BackColor = Color.White };
            tblLayoutBottom.Controls.Add(cardInput, 0, 0);

            var tblInputFields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
            tblInputFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblInputFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            txtMaDT = CreateMaterialTextBox("Mã điện thoại", true, 48);
            txtTenDT = CreateMaterialTextBox("Tên điện thoại", false, 48);
            txtGiaNhap = CreateMaterialTextBox("Giá nhập", false, 48);
            txtGiaBan = CreateMaterialTextBox("Giá bán", false, 48);
            txtSoLuong = CreateMaterialTextBox("Số lượng tồn", false, 48);
            cmbHangSX = CreateMaterialComboBox("Hãng sản xuất", 48);

            tblInputFields.Controls.Add(txtMaDT, 0, 0);
            tblInputFields.Controls.Add(txtTenDT, 1, 0);
            tblInputFields.Controls.Add(txtGiaNhap, 0, 1);
            tblInputFields.Controls.Add(txtGiaBan, 1, 1);
            tblInputFields.Controls.Add(txtSoLuong, 0, 2);
            tblInputFields.Controls.Add(cmbHangSX, 1, 2);
            cardInput.Controls.Add(tblInputFields);

            MaterialCard cardImage = new MaterialCard { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 3, 0), Padding = new Padding(3), BackColor = Color.White };
            tblLayoutBottom.Controls.Add(cardImage, 1, 0);

            var pnlImageSection = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0) };
            picHinhAnh = new PictureBox { Width = 100, Height = 100, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.LightGray, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(3, 3, 3, 3) };
            btnChonAnh = CreateActionButton("CHỌN ẢNH", Primary.Indigo500, 100);
            btnChonAnh.Width = 100;
            btnChonAnh.Margin = new Padding(3, 0, 3, 0);
            btnChonAnh.Click += (s, e) => ChonAnh();

            pnlImageSection.Controls.Add(picHinhAnh);
            pnlImageSection.Controls.Add(btnChonAnh);
            cardImage.Controls.Add(pnlImageSection);
            cardImage.SizeChanged += (s, e) => pnlImageSection.Location = new Point((cardImage.Width - pnlImageSection.Width) / 2, (cardImage.Height - pnlImageSection.Height) / 2);

            MaterialCard cardControls = new MaterialCard { Dock = DockStyle.Fill, Padding = new Padding(5), BackColor = Color.White };
            tblLayoutBottom.Controls.Add(cardControls, 2, 0);

            var pnlControls = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Padding = new Padding(0) };

            btnThem = CreateActionButton("THÊM MỚI", Primary.Green500, 90);
            btnSua = CreateActionButton("CẬP NHẬT", Primary.Blue500, 90);
            btnXoa = CreateActionButton("XOÁ", Primary.Red500, 90);
            btnTimKiem = CreateActionButton("TÌM KIẾM", Primary.Orange500, 90);
            btnReset = CreateActionButton("LÀM MỚI", Primary.Grey500, 90);

            btnThem.Click += (s, e) => ThemSanPham();
            btnSua.Click += (s, e) => SuaSanPham();
            btnXoa.Click += (s, e) => XoaSanPham();
            btnTimKiem.Click += (s, e) => TimKiemSanPham();
            btnReset.Click += (s, e) => ResetForm();

            pnlControls.Controls.Add(btnThem);
            pnlControls.Controls.Add(btnSua);
            pnlControls.Controls.Add(btnXoa);
            pnlControls.Controls.Add(btnTimKiem);
            pnlControls.Controls.Add(btnReset);
            cardControls.Controls.Add(pnlControls);
        }
        // ******************** (KẾT THÚC InitializeLayout() ĐÃ SỬA) ********************


        private void LoadDataToDGV(List<DienThoai> products)
        {
            dgvDienThoai.DataSource = null;
            var displayList = products.Select(p => new
            {
                p.MaDT,
                p.TenDT,
                GiaBan = p.GiaBan.ToString("N0"),
                GiaNhap = p.GiaNhap.ToString("N0"),
                p.SoLuongTon,
                p.TenHangSX
            }).ToList();

            dgvDienThoai.DataSource = displayList;
            SetupDGVColumns();
        }

        private void SetupDGVColumns()
        {
            if (dgvDienThoai.Columns.Count > 0)
            {
                dgvDienThoai.Columns[0].HeaderText = "Mã DT";
                dgvDienThoai.Columns[1].HeaderText = "Tên Điện Thoại";
                dgvDienThoai.Columns[2].HeaderText = "Giá Bán (VNĐ)";
                dgvDienThoai.Columns[3].HeaderText = "Giá Nhập (VNĐ)";
                dgvDienThoai.Columns[4].HeaderText = "Số Lượng Tồn";
                dgvDienThoai.Columns[5].HeaderText = "Hãng SX";
                dgvDienThoai.AutoResizeColumns();
            }
        }

        private void ResetForm()
        {
            txtMaDT.Clear();
            txtTenDT.Clear();
            txtGiaBan.Clear();
            txtGiaNhap.Clear();
            txtSoLuong.Clear();
            cmbHangSX.SelectedIndex = -1;
            picHinhAnh.Image = null;
            txtMaDT.ReadOnly = false;
            currentImagePath = null;
        }

        private void LoadSelectedProductToInput()
        {
            // Code LoadSelectedProductToInput() (giữ nguyên logic đã sửa lần trước)
            if (dgvDienThoai.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvDienThoai.SelectedRows[0];
                string maDT = row.Cells["MaDT"].Value?.ToString();

                var product = ProductList.FirstOrDefault(p => p.MaDT == maDT);

                if (product != null)
                {
                    txtMaDT.Text = product.MaDT;
                    txtTenDT.Text = product.TenDT;
                    txtGiaBan.Text = product.GiaBan.ToString("N0");
                    txtGiaNhap.Text = product.GiaNhap.ToString("N0");
                    txtSoLuong.Text = product.SoLuongTon.ToString();
                    cmbHangSX.SelectedItem = product.TenHangSX;
                    txtMaDT.ReadOnly = true;

                    currentImagePath = product.HinhAnhURL;
                    if (!string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
                    {
                        try
                        {
                            using (var stream = new FileStream(currentImagePath, FileMode.Open, FileAccess.Read))
                            {
                                picHinhAnh.Image = (Image)Image.FromStream(stream).Clone();
                            }
                        }
                        catch
                        {
                            picHinhAnh.Image = null;
                        }
                    }
                    else
                    {
                        picHinhAnh.Image = null;
                    }
                }
            }
        }

        private bool ValidateInputs(bool isAdding)
        {
            string cleanedGiaBan = txtGiaBan.Text.Replace(",", "").Replace(".", "");
            string cleanedGiaNhap = txtGiaNhap.Text.Replace(",", "").Replace(".", "");

            if (string.IsNullOrWhiteSpace(txtMaDT.Text) || string.IsNullOrWhiteSpace(txtTenDT.Text) || string.IsNullOrWhiteSpace(cleanedGiaBan) || string.IsNullOrWhiteSpace(cleanedGiaNhap) || string.IsNullOrWhiteSpace(txtSoLuong.Text) || cmbHangSX.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng điền đủ Mã, Tên, Giá bán, Giá nhập, Số lượng và chọn Hãng sản xuất.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(cleanedGiaBan, out decimal giaBan) ||
                !decimal.TryParse(cleanedGiaNhap, out decimal giaNhap) ||
                !int.TryParse(txtSoLuong.Text, out int soLuong))
            {
                MessageBox.Show("Giá và Số lượng phải là các số hợp lệ.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (giaBan <= 0 || giaNhap <= 0 || soLuong < 0)
            {
                MessageBox.Show("Giá bán, Giá nhập phải lớn hơn 0. Số lượng tồn không được âm.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // CẢI THIỆN: Logic lưu ảnh vào thư mục Images/Products
        private string SaveProductImage()
        {
            if (currentImagePath == null || !File.Exists(currentImagePath)) return string.Empty;

            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "Images", "Products");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                string fileExtension = Path.GetExtension(currentImagePath);
                string newFileName = $"{txtMaDT.Text}_{DateTime.Now.Ticks}{fileExtension}";
                string fullDestPath = Path.Combine(folderPath, newFileName);

                File.Copy(currentImagePath, fullDestPath, true);
                return fullDestPath; // Trả về đường dẫn tuyệt đối để lưu vào DB
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ảnh sản phẩm: " + ex.Message, "Lỗi File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private void ThemSanPham()
        {
            if (!ValidateInputs(true)) return;

            string maHangSX = manufacturerList.FirstOrDefault(h => h.TenHangSX == cmbHangSX.SelectedItem?.ToString())?.MaHangSX;
            string hinhAnhURL = SaveProductImage(); // LƯU VÀ LẤY ĐƯỜNG DẪN MỚI

            var newProduct = new DienThoai
            {
                MaDT = txtMaDT.Text,
                TenDT = txtTenDT.Text,
                GiaBan = decimal.Parse(txtGiaBan.Text.Replace(",", "").Replace(".", "")),
                GiaNhap = decimal.Parse(txtGiaNhap.Text.Replace(",", "").Replace(".", "")),
                SoLuongTon = int.Parse(txtSoLuong.Text),
                MaHangSX = maHangSX,
                HinhAnhURL = hinhAnhURL // Lưu đường dẫn ảnh đã lưu
            };

            try
            {
                dataAccess.AddDienThoai(newProduct);
                LoadAllData();
                MessageBox.Show("Thêm sản phẩm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SuaSanPham()
        {
            if (!ValidateInputs(false) || txtMaDT.ReadOnly == false)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật từ danh sách.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHangSX = manufacturerList.FirstOrDefault(h => h.TenHangSX == cmbHangSX.SelectedItem?.ToString())?.MaHangSX;
            string hinhAnhURL = (currentImagePath != null && File.Exists(currentImagePath) && currentImagePath.Contains(Application.StartupPath))
                                ? currentImagePath // Giữ nguyên đường dẫn nếu không có ảnh mới được chọn
                                : SaveProductImage(); // Lưu ảnh mới nếu đường dẫn cũ là null/không tồn tại hoặc là đường dẫn tạm

            var updatedProduct = new DienThoai
            {
                MaDT = txtMaDT.Text,
                TenDT = txtTenDT.Text,
                GiaBan = decimal.Parse(txtGiaBan.Text.Replace(",", "").Replace(".", "")),
                GiaNhap = decimal.Parse(txtGiaNhap.Text.Replace(",", "").Replace(".", "")),
                SoLuongTon = int.Parse(txtSoLuong.Text),
                MaHangSX = maHangSX,
                HinhAnhURL = hinhAnhURL
            };

            try
            {
                dataAccess.UpdateDienThoai(updatedProduct);
                LoadAllData();
                MessageBox.Show("Cập nhật sản phẩm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaSanPham()
        {
            string maDT = txtMaDT.Text;

            if (string.IsNullOrEmpty(maDT) || txtMaDT.ReadOnly == false)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Lỗi thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Xác nhận xóa sản phẩm {maDT}?", "Xác nhận xóa", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    dataAccess.DeleteDienThoai(maDT);
                    LoadAllData();
                    MessageBox.Show("Xóa sản phẩm thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void TimKiemSanPham()
        {
            string keyword = txtTimKiem.Text.ToLower();

            var filteredList = ProductList.Where(p =>
                p.MaDT.ToLower().Contains(keyword) ||
                p.TenDT.ToLower().Contains(keyword) ||
                (p.TenHangSX != null && p.TenHangSX.ToLower().Contains(keyword))
            ).ToList();

            LoadDataToDGV(filteredList);
        }

        private void ChonAnh()
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";
            if (open.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Đọc ảnh và clone để giữ file không bị khóa
                    using (var stream = new FileStream(open.FileName, FileMode.Open, FileAccess.Read))
                    {
                        picHinhAnh.Image = (Image)Image.FromStream(stream).Clone();
                    }
                    currentImagePath = open.FileName; // LƯU ĐƯỜNG DẪN ẢNH TẠM
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể tải ảnh. Lỗi: " + ex.Message);
                }
            }
        }

        // ==================== HÀM TIỆN ÍCH ====================

        private DataGridView CreateDataGridView()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(48, 63, 159), ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold) },
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            };
        }
        private MaterialTextBox CreateMaterialTextBox(string hint, bool readOnly, int height)
        {
            return new MaterialTextBox { Hint = hint, Dock = DockStyle.Fill, Height = height, Margin = new Padding(0, 1, 0, 1), ReadOnly = readOnly };
        }
        private MaterialComboBox CreateMaterialComboBox(string hint, int height)
        {
            var cmb = new MaterialComboBox { Hint = hint, Dock = DockStyle.Fill, Height = height, Margin = new Padding(0, 1, 0, 1) };
            return cmb;
        }
        private MaterialButton CreateActionButton(string text, Primary primaryColor, int width)
        {
            var btn = new MaterialButton { Text = text, Width = width, Height = 35, Margin = new Padding(2), Type = MaterialButton.MaterialButtonType.Contained, UseAccentColor = (primaryColor == Primary.Red500) };
            return btn;
        }

        // --- DESIGNER CODE ---
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "frmDienThoai";
            this.Load += new System.EventHandler(this.frmDienThoai_Load);
            this.ResumeLayout(false);
        }

        private void frmDienThoai_Load(object sender, EventArgs e)
        {

        }
    }
}