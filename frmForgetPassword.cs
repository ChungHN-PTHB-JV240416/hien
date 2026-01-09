using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;
using MaterialSkin;
using QuanLyBanDienThoai.Data;
using QuanLyBanDienThoai.Models;
using QuanLyBanDienThoai.Utils;
using System.Linq;

namespace QuanLyBanDienThoai.Forms
{
    // Form mới để xử lý quên mật khẩu qua OTP
    public class frmForgetPassword : MaterialForm
    {
        private MaterialTextBox2 txtEmail, txtOTP, txtMatKhauMoi, txtXacNhanMatKhau;
        private MaterialButton btnGuiMa, btnXacNhan, btnDoiMatKhau;
        private MaterialTabControl tabControl;

        private DataAccess dataAccess;
        private string currentOTP;
        private string currentEmail;

        public frmForgetPassword()
        {
            dataAccess = new DataAccess();
            var skin = MaterialSkinManager.Instance;
            skin.AddFormToManage(this);
            InitializeCustomComponents();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmForgetPassword
            // 
            this.ClientSize = new System.Drawing.Size(400, 500);
            this.Name = "frmForgetPassword";
            this.Load += new System.EventHandler(this.frmForgetPassword_Load);
            this.ResumeLayout(false);

        }

        private void InitializeCustomComponents()
        {
            this.Text = "Khôi phục Mật khẩu";
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.Sizable = false;

            tabControl = new MaterialTabControl { Dock = DockStyle.Fill };
            this.Controls.Add(tabControl);

            TabPage tab1 = new TabPage("Bước 1: Xác nhận Email");
            TabPage tab2 = new TabPage("Bước 2: Xác nhận Mã OTP");
            TabPage tab3 = new TabPage("Bước 3: Đặt lại Mật khẩu");

            tabControl.TabPages.Add(tab1);
            tabControl.TabPages.Add(tab2);
            tabControl.TabPages.Add(tab3);

            // Ẩn tab header (Chỉ cho phép chuyển tab bằng nút bấm)
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.Appearance = TabAppearance.FlatButtons;
            tabControl.ItemSize = new Size(0, 1);

            // --- Tab 1: Xác nhận Email ---
            SetupTab1(tab1);
            // --- Tab 2: Xác nhận Mã OTP ---
            SetupTab2(tab2);
            // --- Tab 3: Đặt lại Mật khẩu ---
            SetupTab3(tab3);

            tabControl.SelectedIndex = 0; // Bắt đầu ở bước 1
        }

        private void SetupTab1(TabPage tab)
        {
            tab.Padding = new Padding(30);
            tab.BackColor = Color.WhiteSmoke;

            txtEmail = new MaterialTextBox2 { Hint = "Email đăng ký", Width = 400, Location = new Point(30, 50) };
            btnGuiMa = new MaterialButton { Text = "GỬI MÃ KHÔI PHỤC", Width = 250, Height = 40, Location = new Point(30, 120) };
            btnGuiMa.Click += BtnGuiMa_Click;

            tab.Controls.AddRange(new Control[] { txtEmail, btnGuiMa });
        }

        private void frmForgetPassword_Load(object sender, EventArgs e)
        {

        }

        private void SetupTab2(TabPage tab)
        {
            tab.Padding = new Padding(30);
            tab.BackColor = Color.WhiteSmoke;

            txtOTP = new MaterialTextBox2 { Hint = "Nhập Mã OTP (6 chữ số)", Width = 400, Location = new Point(30, 50) };
            btnXacNhan = new MaterialButton { Text = "XÁC NHẬN MÃ", Width = 250, Height = 40, Location = new Point(30, 120) };
            btnXacNhan.Click += BtnXacNhan_Click;

            tab.Controls.AddRange(new Control[] { txtOTP, btnXacNhan });
        }

        private void SetupTab3(TabPage tab)
        {
            tab.Padding = new Padding(30);
            tab.BackColor = Color.WhiteSmoke;

            txtMatKhauMoi = new MaterialTextBox2 { Hint = "Mật khẩu mới", UseSystemPasswordChar = true, Width = 400, Location = new Point(30, 50) };
            txtXacNhanMatKhau = new MaterialTextBox2 { Hint = "Xác nhận mật khẩu mới", UseSystemPasswordChar = true, Width = 400, Location = new Point(30, 120) };
            btnDoiMatKhau = new MaterialButton { Text = "ĐẶT LẠI MẬT KHẨU", Width = 250, Height = 40, Location = new Point(30, 200) };
            btnDoiMatKhau.Click += BtnDoiMatKhau_Click;

            tab.Controls.AddRange(new Control[] { txtMatKhauMoi, txtXacNhanMatKhau, btnDoiMatKhau });
        }


        // --- LOGIC XÁC THỰC ---

        private void BtnGuiMa_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Vui lòng nhập email.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Kiểm tra email có tồn tại trong DB không
            if (!dataAccess.CheckEmailExists(email))
            {
                MessageBox.Show("Email này chưa được đăng ký trong hệ thống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // 2. Gửi mã OTP qua Email
                string otp = EmailService.GenerateAndSendOTP(email);
                currentOTP = otp;
                currentEmail = email;

                MessageBox.Show($"Mã khôi phục đã được gửi đến email {email}. Vui lòng kiểm tra hộp thư (cả spam).", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 3. Chuyển sang bước 2
                tabControl.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi mã: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            if (txtOTP.Text.Trim() == currentOTP && !string.IsNullOrEmpty(currentOTP))
            {
                MessageBox.Show("Xác nhận mã thành công! Mời bạn đặt lại mật khẩu.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tabControl.SelectedIndex = 2; // Chuyển sang bước 3
            }
            else
            {
                MessageBox.Show("Mã OTP không chính xác hoặc đã hết hạn. Vui lòng thử lại.", "Lỗi xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string mkMoi = txtMatKhauMoi.Text.Trim();
            string xacNhan = txtXacNhanMatKhau.Text.Trim();

            if (string.IsNullOrWhiteSpace(mkMoi) || mkMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu mới và Xác nhận mật khẩu phải khớp và không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Cập nhật mật khẩu trong DB
                dataAccess.DoiMatKhau(currentEmail, mkMoi);

                MessageBox.Show("Đặt lại mật khẩu thành công! Bạn có thể đăng nhập ngay.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}