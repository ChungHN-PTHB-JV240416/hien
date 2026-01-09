using System;
using System.Windows.Forms;
using MaterialSkin.Controls;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Models;

namespace QuanLyBanDienThoai.Forms
{
    public class frmLichSuMua : MaterialForm
    {
        private string _maKH;
        private DataAccess _dataAccess;
        private MaterialListView dgvLichSu;

        public frmLichSuMua(string maKH)
        {
            _maKH = maKH;
            _dataAccess = new DataAccess();
            InitializeComponent();
            InitializeLayout();
            LoadData();
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ClientSize = new System.Drawing.Size(800, 500); this.StartPosition = FormStartPosition.CenterScreen; this.Text = "Lịch Sử Mua Hàng"; this.ResumeLayout(false); }

        private void InitializeLayout()
        {
            dgvLichSu = new MaterialListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true };

            // FIX: Tăng độ rộng các cột lên gấp đôi để tránh cắt xén (150 -> 300)
            dgvLichSu.Columns.Add("Mã HĐ", 180);
            dgvLichSu.Columns.Add("Ngày Mua", 180);
            dgvLichSu.Columns.Add("Tổng Tiền", 180);
            dgvLichSu.Columns.Add("Trạng Thái", 180);
            this.Controls.Add(dgvLichSu);
        }

        private void LoadData()
        {
            try
            {
                // Gọi hàm GetHoaDonsByMaKH (Đã có trong DataAccess mới)
                var list = _dataAccess.GetHoaDonsByMaKH(_maKH);
                dgvLichSu.Items.Clear();
                foreach (var hd in list)
                {
                    var item = new ListViewItem(hd.MaHD);
                    item.SubItems.Add(hd.NgayLap.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(hd.TongTien.ToString("N0") + " VNĐ");
                    item.SubItems.Add(hd.TrangThai);
                    dgvLichSu.Items.Add(item);
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}