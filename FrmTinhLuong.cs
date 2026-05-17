using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public class FrmTinhLuong : Form
    {
        private readonly string connStr =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QuanLyCafe;
              Integrated Security=True";

        DateTimePicker dtpTuNgay;
        DateTimePicker dtpDenNgay;
        Button btnTinh;
        Button btnXuatCSV;
        DataGridView dgvLuong;
        Label lblTongLuong;

        public FrmTinhLuong()
        {
            InitializeComponent();
            LoadLuong();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(245, 242, 238);

            Label title = new Label();
            title.Text = "TÍNH LƯƠNG NHÂN VIÊN";
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(45, 32, 26);
            title.Location = new Point(30, 25);
            title.Size = new Size(600, 45);

            Label lblTu = new Label();
            lblTu.Text = "Từ ngày:";
            lblTu.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTu.Location = new Point(30, 95);
            lblTu.Size = new Size(90, 30);

            dtpTuNgay = new DateTimePicker();
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(120, 95);
            dtpTuNgay.Size = new Size(150, 30);
            dtpTuNgay.Value = DateTime.Today;

            Label lblDen = new Label();
            lblDen.Text = "Đến ngày:";
            lblDen.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblDen.Location = new Point(300, 95);
            lblDen.Size = new Size(95, 30);

            dtpDenNgay = new DateTimePicker();
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(400, 95);
            dtpDenNgay.Size = new Size(150, 30);
            dtpDenNgay.Value = DateTime.Today;

            btnTinh = new Button();
            btnTinh.Text = "Tính lương";
            btnTinh.Location = new Point(580, 90);
            btnTinh.Size = new Size(130, 38);
            btnTinh.BackColor = Color.LightGreen;
            btnTinh.FlatStyle = FlatStyle.Flat;
            btnTinh.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnTinh.Click += (s, e) => LoadLuong();

            btnXuatCSV = new Button();
            btnXuatCSV.Text = "Xuất CSV";
            btnXuatCSV.Location = new Point(730, 90);
            btnXuatCSV.Size = new Size(130, 38);
            btnXuatCSV.BackColor = Color.LightSkyBlue;
            btnXuatCSV.FlatStyle = FlatStyle.Flat;
            btnXuatCSV.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnXuatCSV.Click += BtnXuatCSV_Click;

            lblTongLuong = new Label();
            lblTongLuong.Text = "Tổng lương: 0đ";
            lblTongLuong.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTongLuong.ForeColor = Color.FromArgb(120, 60, 20);
            lblTongLuong.Location = new Point(30, 150);
            lblTongLuong.Size = new Size(700, 35);

            dgvLuong = new DataGridView();
            dgvLuong.Location = new Point(30, 200);
            dgvLuong.Size = new Size(1100, 470);
            dgvLuong.BackgroundColor = Color.White;
            dgvLuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLuong.AllowUserToAddRows = false;
            dgvLuong.AllowUserToDeleteRows = false;
            dgvLuong.ReadOnly = true;
            dgvLuong.RowHeadersVisible = false;

            this.Controls.Add(title);
            this.Controls.Add(lblTu);
            this.Controls.Add(dtpTuNgay);
            this.Controls.Add(lblDen);
            this.Controls.Add(dtpDenNgay);
            this.Controls.Add(btnTinh);
            this.Controls.Add(btnXuatCSV);
            this.Controls.Add(lblTongLuong);
            this.Controls.Add(dgvLuong);
        }

        private void LoadLuong()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                        SELECT
                            HoTen AS [Nhân viên],
                            COUNT(*) AS [Số ca],
                            CAST(SUM(DATEDIFF(MINUTE, GioVao, GioRa)) / 60.0 AS DECIMAL(18,2)) AS [Tổng giờ],
                            MAX(LuongGio) AS [Lương/giờ],
                            CAST(SUM((DATEDIFF(MINUTE, GioVao, GioRa) / 60.0) * LuongGio) AS DECIMAL(18,0)) AS [Tiền lương]
                        FROM ChamCa
                        WHERE GioRa IS NOT NULL
                          AND CAST(GioVao AS DATE) BETWEEN @TuNgay AND @DenNgay
                        GROUP BY HoTen
                        ORDER BY HoTen";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date);
                        cmd.Parameters.AddWithValue("@DenNgay", dtpDenNgay.Value.Date);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvLuong.DataSource = dt;

                        decimal tongLuong = 0;

                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["Tiền lương"] != DBNull.Value)
                                tongLuong += Convert.ToDecimal(row["Tiền lương"]);
                        }

                        lblTongLuong.Text = "Tổng lương: " + tongLuong.ToString("N0") + "đ";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính lương:\n" + ex.Message);
            }
        }

        private void BtnXuatCSV_Click(object sender, EventArgs e)
        {
            if (dgvLuong.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.");
                return;
            }

            try
            {
                string folder = Path.Combine(Application.StartupPath, "BaoCaoLuong");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string file = Path.Combine(folder, "BangLuong_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");

                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < dgvLuong.Columns.Count; i++)
                {
                    sb.Append(dgvLuong.Columns[i].HeaderText);
                    if (i < dgvLuong.Columns.Count - 1) sb.Append(",");
                }

                sb.AppendLine();

                foreach (DataGridViewRow row in dgvLuong.Rows)
                {
                    for (int i = 0; i < dgvLuong.Columns.Count; i++)
                    {
                        object value = row.Cells[i].Value;
                        sb.Append(value == null ? "" : value.ToString());
                        if (i < dgvLuong.Columns.Count - 1) sb.Append(",");
                    }

                    sb.AppendLine();
                }

                File.WriteAllText(file, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("Đã xuất bảng lương:\n" + file);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất CSV:\n" + ex.Message);
            }
        }
    }
}