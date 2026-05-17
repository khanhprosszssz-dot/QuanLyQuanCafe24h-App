using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public class FrmChamCa : Form
    {
        private readonly string connStr =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QuanLyCafe;
              Integrated Security=True";

        Label lblTrangThai;
        NumericUpDown numLuongGio;
        Button btnVaoCa;
        Button btnRaCa;
        Button btnTaiLai;
        DataGridView dgvChamCa;

        public FrmChamCa()
        {
            InitializeComponent();
            LoadChamCa();
            LoadTrangThai();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(245, 242, 238);

            Label title = new Label();
            title.Text = "CHẤM CA NHÂN VIÊN";
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(45, 32, 26);
            title.Location = new Point(30, 25);
            title.Size = new Size(600, 45);

            lblTrangThai = new Label();
            lblTrangThai.Text = "Trạng thái: ";
            lblTrangThai.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTrangThai.ForeColor = Color.FromArgb(45, 32, 26);
            lblTrangThai.Location = new Point(30, 90);
            lblTrangThai.Size = new Size(700, 35);

            Label lblLuong = new Label();
            lblLuong.Text = "Lương / giờ:";
            lblLuong.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblLuong.Location = new Point(30, 145);
            lblLuong.Size = new Size(120, 30);

            numLuongGio = new NumericUpDown();
            numLuongGio.Location = new Point(150, 145);
            numLuongGio.Size = new Size(160, 30);
            numLuongGio.Minimum = 10000;
            numLuongGio.Maximum = 500000;
            numLuongGio.Value = 25000;
            numLuongGio.Increment = 5000;
            numLuongGio.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            btnVaoCa = CreateButton("Vào ca", 340, 140, Color.LightGreen);
            btnRaCa = CreateButton("Ra ca", 470, 140, Color.LightSalmon);
            btnTaiLai = CreateButton("Tải lại", 600, 140, Color.LightSkyBlue);

            btnVaoCa.Click += BtnVaoCa_Click;
            btnRaCa.Click += BtnRaCa_Click;
            btnTaiLai.Click += (s, e) =>
            {
                LoadChamCa();
                LoadTrangThai();
            };

            dgvChamCa = new DataGridView();
            dgvChamCa.Location = new Point(30, 210);
            dgvChamCa.Size = new Size(1050, 450);
            dgvChamCa.BackgroundColor = Color.White;
            dgvChamCa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChamCa.AllowUserToAddRows = false;
            dgvChamCa.AllowUserToDeleteRows = false;
            dgvChamCa.ReadOnly = true;
            dgvChamCa.RowHeadersVisible = false;

            this.Controls.Add(title);
            this.Controls.Add(lblTrangThai);
            this.Controls.Add(lblLuong);
            this.Controls.Add(numLuongGio);
            this.Controls.Add(btnVaoCa);
            this.Controls.Add(btnRaCa);
            this.Controls.Add(btnTaiLai);
            this.Controls.Add(dgvChamCa);
        }

        private Button CreateButton(string text, int x, int y, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(110, 38);
            btn.BackColor = color;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            return btn;
        }

        private void BtnVaoCa_Click(object sender, EventArgs e)
        {
            if (DangCoCaDangMo())
            {
                MessageBox.Show("Bạn đang trong ca làm rồi. Hãy ra ca trước khi vào ca mới.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                        INSERT INTO ChamCa(UserId, TenDangNhap, HoTen, GioVao, LuongGio, GhiChu)
                        VALUES(@UserId, @TenDangNhap, @HoTen, GETDATE(), @LuongGio, N'Đang làm')";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", Session.UserId);
                        cmd.Parameters.AddWithValue("@TenDangNhap", Session.TenDangNhap);
                        cmd.Parameters.AddWithValue("@HoTen", Session.HoTen);
                        cmd.Parameters.AddWithValue("@LuongGio", numLuongGio.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Vào ca thành công.");
                LoadChamCa();
                LoadTrangThai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi vào ca:\n" + ex.Message);
            }
        }

        private void BtnRaCa_Click(object sender, EventArgs e)
        {
            if (!DangCoCaDangMo())
            {
                MessageBox.Show("Bạn chưa vào ca.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                        UPDATE ChamCa
                        SET GioRa = GETDATE(),
                            GhiChu = N'Đã ra ca'
                        WHERE UserId = @UserId
                          AND GioRa IS NULL";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", Session.UserId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ra ca thành công.");
                LoadChamCa();
                LoadTrangThai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ra ca:\n" + ex.Message);
            }
        }

        private bool DangCoCaDangMo()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM ChamCa
                    WHERE UserId = @UserId
                      AND GioRa IS NULL";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", Session.UserId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        private void LoadTrangThai()
        {
            lblTrangThai.Text = DangCoCaDangMo()
                ? "Trạng thái: Đang trong ca làm"
                : "Trạng thái: Chưa vào ca";
        }

        private void LoadChamCa()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                        SELECT
                            HoTen AS [Nhân viên],
                            GioVao AS [Giờ vào],
                            GioRa AS [Giờ ra],
                            LuongGio AS [Lương/giờ],
                            CASE
                                WHEN GioRa IS NULL THEN N'Đang làm'
                                ELSE CAST(CAST(DATEDIFF(MINUTE, GioVao, GioRa) / 60.0 AS DECIMAL(18,2)) AS NVARCHAR(50))
                            END AS [Số giờ],
                            GhiChu AS [Ghi chú]
                        FROM ChamCa
                        WHERE CAST(GioVao AS DATE) = CAST(GETDATE() AS DATE)
                        ORDER BY GioVao DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvChamCa.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chấm ca:\n" + ex.Message);
            }
        }
    }
}