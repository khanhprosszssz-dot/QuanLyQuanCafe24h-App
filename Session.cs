namespace QuanLyQuanCafe
{
    public static class Session
    {
        public static int UserId { get; set; }
        public static string TenDangNhap { get; set; }
        public static string HoTen { get; set; }
        public static string VaiTro { get; set; }

        public static void Clear()
        {
            UserId = 0;
            TenDangNhap = "";
            HoTen = "";
            VaiTro = "";
        }
    }
}