using System.Windows.Forms;

namespace QuanLyBanDienThoai.Utils
{
    /// <summary>
    /// Lớp tiện ích tĩnh chứa các phương thức hỗ trợ cho việc quản lý Form.
    /// </summary>
    public static class FormHelper
    {
        /// <summary>
        /// Mở một Form mới và ẩn Form hiện tại. Khi Form mới đóng, Form hiện tại sẽ hiển thị lại.
        /// </summary>
        /// <param name="currentForm">Form hiện tại đang mở.</param>
        /// <param name="newForm">Form mới cần mở.</param>
        public static void OpenForm(Form currentForm, Form newForm)
        {
            // Đăng ký sự kiện FormClosed cho Form mới. Khi Form mới đóng, Form hiện tại sẽ hiển thị lại.
            newForm.FormClosed += (s, args) => currentForm.Show();
            // Ẩn Form hiện tại.
            currentForm.Hide();
            // Hiển thị Form mới.
            newForm.Show();
        }
    }
}
