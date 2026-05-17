using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public class FrmLogin : Form
    {
        private readonly string connStr =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QuanLyCafe;
              Integrated Security=True";

        TextBox txtUser;
        TextBox txtPass;
        CheckBox chkShowPass;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Đăng nhập hệ thống";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(430, 330);
            this.BackColor = Color.WhiteSmoke;

            Label lblTitle = new Label();
            lblTitle.Text = "ĐĂNG NHẬP QUÁN CAFE 24H";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(20, 25);
            lblTitle.Size = new Size(390, 40);

            Label lblUser = new Label();
            lblUser.Text = "Tên đăng nhập:";
            lblUser.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblUser.Location = new Point(45, 90);
            lblUser.Size = new Size(130, 25);

            txtUser = new TextBox();
            txtUser.Font = new Font("Segoe UI", 10);
            txtUser.Location = new Point(180, 88);
            txtUser.Size = new Size(200, 25);

            Label lblPass = new Label();
            lblPass.Text = "Mật khẩu:";
            lblPass.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPass.Location = new Point(45, 135);
            lblPass.Size = new Size(130, 25);

            txtPass = new TextBox();
            txtPass.Font = new Font("Segoe UI", 10);
            txtPass.Location = new Point(180, 133);
            txtPass.Size = new Size(200, 25);
            txtPass.PasswordChar = '*';

            chkShowPass = new CheckBox();
            chkShowPass.Text = "Hiện mật khẩu";
            chkShowPass.Font = new Font("Segoe UI", 9);
            chkShowPass.Location = new Point(180, 165);
            chkShowPass.Size = new Size(150, 25);
            chkShowPass.CheckedChanged += ChkShowPass_CheckedChanged;

            Button btnLogin = new Button();
            btnLogin.Text = "Đăng nhập";
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogin.BackColor = Color.LightSalmon;
            btnLogin.Location = new Point(45, 215);
            btnLogin.Size = new Size(105, 38);
            btnLogin.Click += BtnLogin_Click;

            Button btnRegister = new Button();
            btnRegister.Text = "Đăng ký";
            btnRegister.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRegister.BackColor = Color.LightGreen;
            btnRegister.Location = new Point(162, 215);
            btnRegister.Size = new Size(105, 38);
            btnRegister.Click += BtnRegister_Click;

            Button btnExit = new Button();
            btnExit.Text = "Thoát";
            btnExit.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnExit.BackColor = Color.Gainsboro;
            btnExit.Location = new Point(279, 215);
            btnExit.Size = new Size(105, 38);
            btnExit.Click += BtnExit_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(chkShowPass);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);
            this.Controls.Add(btnExit);

            this.AcceptButton = btnLogin;
        }

        private void ChkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.PasswordChar = chkShowPass.Checked ? '\0' : '*';
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu.");
                return;
            }

            string passwordHash = SecurityHelper.HashPassword(password);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                        SELECT Id, TenDangNhap, HoTen, VaiTro
                        FROM TaiKhoan
                        WHERE TenDangNhap = @TenDangNhap
                          AND MatKhauHash = @MatKhauHash
                          AND TrangThai = 1";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenDangNhap", username);
                        cmd.Parameters.AddWithValue("@MatKhauHash", passwordHash);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                Session.UserId = Convert.ToInt32(rd["Id"]);
                                Session.TenDangNhap = rd["TenDangNhap"].ToString();
                                Session.HoTen = rd["HoTen"].ToString();
                                Session.VaiTro = rd["VaiTro"].ToString();

                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Sai tài khoản hoặc mật khẩu.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập:\n" + ex.Message);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            FrmDangKy f = new FrmDangKy();
            f.ShowDialog();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}