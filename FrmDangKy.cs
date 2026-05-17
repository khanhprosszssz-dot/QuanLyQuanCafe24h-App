using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public class FrmDangKy : Form
    {
        private readonly string connStr =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QuanLyCafe;
              Integrated Security=True";

        TextBox txtHoTen;
        TextBox txtUser;
        TextBox txtPass;
        TextBox txtConfirm;
        CheckBox chkShowPass;

        public FrmDangKy()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Đăng ký tài khoản";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(460, 390);
            this.BackColor = Color.WhiteSmoke;

            Label lblTitle = new Label();
            lblTitle.Text = "ĐĂNG KÝ TÀI KHOẢN";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(20, 25);
            lblTitle.Size = new Size(420, 40);

            Label lblHoTen = new Label();
            lblHoTen.Text = "Họ tên:";
            lblHoTen.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblHoTen.Location = new Point(45, 90);
            lblHoTen.Size = new Size(140, 25);

            txtHoTen = new TextBox();
            txtHoTen.Font = new Font("Segoe UI", 10);
            txtHoTen.Location = new Point(190, 88);
            txtHoTen.Size = new Size(220, 25);

            Label lblUser = new Label();
            lblUser.Text = "Tên đăng nhập:";
            lblUser.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblUser.Location = new Point(45, 130);
            lblUser.Size = new Size(140, 25);

            txtUser = new TextBox();
            txtUser.Font = new Font("Segoe UI", 10);
            txtUser.Location = new Point(190, 128);
            txtUser.Size = new Size(220, 25);

            Label lblPass = new Label();
            lblPass.Text = "Mật khẩu:";
            lblPass.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPass.Location = new Point(45, 170);
            lblPass.Size = new Size(140, 25);

            txtPass = new TextBox();
            txtPass.Font = new Font("Segoe UI", 10);
            txtPass.Location = new Point(190, 168);
            txtPass.Size = new Size(220, 25);
            txtPass.PasswordChar = '*';

            Label lblConfirm = new Label();
            lblConfirm.Text = "Nhập lại mật khẩu:";
            lblConfirm.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblConfirm.Location = new Point(45, 210);
            lblConfirm.Size = new Size(140, 25);

            txtConfirm = new TextBox();
            txtConfirm.Font = new Font("Segoe UI", 10);
            txtConfirm.Location = new Point(190, 208);
            txtConfirm.Size = new Size(220, 25);
            txtConfirm.PasswordChar = '*';

            chkShowPass = new CheckBox();
            chkShowPass.Text = "Hiện mật khẩu";
            chkShowPass.Font = new Font("Segoe UI", 9);
            chkShowPass.Location = new Point(190, 240);
            chkShowPass.Size = new Size(150, 25);
            chkShowPass.CheckedChanged += ChkShowPass_CheckedChanged;

            Button btnRegister = new Button();
            btnRegister.Text = "Đăng ký";
            btnRegister.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRegister.BackColor = Color.LightGreen;
            btnRegister.Location = new Point(95, 300);
            btnRegister.Size = new Size(120, 38);
            btnRegister.Click += BtnRegister_Click;

            Button btnCancel = new Button();
            btnCancel.Text = "Hủy";
            btnCancel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancel.BackColor = Color.Gainsboro;
            btnCancel.Location = new Point(245, 300);
            btnCancel.Size = new Size(120, 38);
            btnCancel.Click += BtnCancel_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblHoTen);
            this.Controls.Add(txtHoTen);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(lblConfirm);
            this.Controls.Add(txtConfirm);
            this.Controls.Add(chkShowPass);
            this.Controls.Add(btnRegister);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnRegister;
        }

        private void ChkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            char c = chkShowPass.Checked ? '\0' : '*';

            txtPass.PasswordChar = c;
            txtConfirm.PasswordChar = c;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();
            string confirm = txtConfirm.Text.Trim();

            if (hoTen == "" || username == "" || password == "" || confirm == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            if (username.Length < 4)
            {
                MessageBox.Show("Tên đăng nhập phải từ 4 ký tự trở lên.");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải từ 6 ký tự trở lên.");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";

                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@TenDangNhap", username);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Tên đăng nhập đã tồn tại.");
                            return;
                        }
                    }

                    string passwordHash = SecurityHelper.HashPassword(password);

                    string insertSql = @"
                        INSERT INTO TaiKhoan(TenDangNhap, MatKhauHash, HoTen, VaiTro, NgayTao, TrangThai)
                        VALUES(@TenDangNhap, @MatKhauHash, @HoTen, N'Nhân viên', GETDATE(), 1)";

                    using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenDangNhap", username);
                        cmd.Parameters.AddWithValue("@MatKhauHash", passwordHash);
                        cmd.Parameters.AddWithValue("@HoTen", hoTen);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đăng ký thành công. Bây giờ bạn có thể đăng nhập.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký:\n" + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}