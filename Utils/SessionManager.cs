using QuanLyBanDienThoai.Models;

namespace QuanLyBanDienThoai.Utils
{
    /// <summary>
    /// Lớp tĩnh (static) để quản lý phiên đăng nhập của người dùng.
    /// Đã được "Đại tu" để hỗ trợ 2 loại người dùng: Admin (NhanVien) và User (KhachHang).
    /// </summary>
    public static class SessionManager
    {
        // Định nghĩa 2 loại vai trò
        public enum UserType
        {
            None,
            Admin,
            User
        }

        public static UserType CurrentUserType { get; private set; } = UserType.None;
        public static NhanVien CurrentAdmin { get; private set; }
        public static KhachHang CurrentUser { get; private set; }
        public static string Role { get; private set; } // Dành riêng cho Admin (ví dụ: "Admin", "SuperAdmin")

        public static bool IsLoggedIn => CurrentUserType != UserType.None;

        /// <summary>
        /// Ghi lại thông tin khi Admin (NhanVien) đăng nhập.
        /// </summary>
        public static void LoginAsAdmin(NhanVien admin, string role)
        {
            Logout(); // Đảm bảo phiên cũ đã sạch
            CurrentUserType = UserType.Admin;
            CurrentAdmin = admin;
            Role = role;
        }

        /// <summary>
        /// Ghi lại thông tin khi User (KhachHaang) đăng nhập.
        /// </summary>
        public static void LoginAsUser(KhachHang user)
        {
            Logout(); // Đảm bảo phiên cũ đã sạch
            CurrentUserType = UserType.User;
            CurrentUser = user;
            Role = "User"; // Khách hàng luôn có vai trò là User
        }

        /// <summary>
        /// (MỚI) Dùng khi User tự cập nhật thông tin
        /// </summary>
        public static void UpdateCurrentUser(KhachHang updatedUser)
        {
            if (CurrentUserType == UserType.User)
            {
                CurrentUser = updatedUser;
            }
        }

        /// <summary>
        /// Xóa thông tin khi người dùng đăng xuất.
        /// </summary>
        public static void Logout()
        {
            CurrentUserType = UserType.None;
            CurrentAdmin = null;
            CurrentUser = null;
            Role = string.Empty;
        }
    }
}