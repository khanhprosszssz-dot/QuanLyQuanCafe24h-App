using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public class FrmDashboard : Form
    {
        private readonly string connStr =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QuanLyCafe;
              Integrated Security=True";

        Label lblDoanhThu;
        Label lblSoLy;
        Label lblSoHoaDon;
        Label lblTrungBinh;
        DataGridView dgvTopMon;
        Button btnTaiLai;

        public FrmDashboard()
        {
            InitializeComponent();
            LoadThongKe();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(245, 242, 238);

            Label title = new Label();
            title.Text = "TỔNG QUAN HÔM NAY";
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(45, 32, 26);
            title.Location = new Point(30, 25);
            title.Size = new Size(600, 45);

            btnTaiLai = new Button();
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnTaiLai.BackColor = Color.FromArgb(255, 188, 100);
            btnTaiLai.FlatStyle = FlatStyle.Flat;
            btnTaiLai.Location = new Point(650, 30);
            btnTaiLai.Size = new Size(120, 38);
            btnTaiLai.Click += (s, e) => LoadThongKe();

            lblDoanhThu = CreateCard("Doanh thu hôm nay", "0đ", 30, 100, Color.FromArgb(255, 238, 214));
            lblSoLy = CreateCard("Ly nước đã bán", "0 ly", 330, 100, Color.FromArgb(224, 242, 254));
            lblSoHoaDon = CreateCard("Số hóa đơn", "0", 630, 100, Color.FromArgb(220, 252, 231));
            lblTrungBinh = CreateCard("Trung bình / hóa đơn", "0đ", 930, 100, Color.FromArgb(252, 231, 243));

            Label lblTop = new Label();
            lblTop.Text = "Top món bán chạy hôm nay";
            lblTop.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTop.ForeColor = Color.FromArgb(45, 32, 26);
            lblTop.Location = new Point(30, 270);
            lblTop.Size = new Size(500, 35);

            dgvTopMon = new DataGridView();
            dgvTopMon.Location = new Point(30, 320);
            dgvTopMon.Size = new Size(1000, 360);
            dgvTopMon.BackgroundColor = Color.White;
            dgvTopMon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopMon.AllowUserToAddRows = false;
            dgvTopMon.AllowUserToDeleteRows = false;
            dgvTopMon.ReadOnly = true;
            dgvTopMon.RowHeadersVisible = false;

            this.Controls.Add(title);
            this.Controls.Add(btnTaiLai);
            this.Controls.Add(lblTop);
            this.Controls.Add(dgvTopMon);
        }

        private Label CreateCard(string title, string value, int x, int y, Color color)
        {
            Panel panel = new Panel();
            panel.Location = new Point(x, y);
            panel.Size = new Size(270, 130);
            panel.BackColor = color;
            panel.BorderStyle = BorderStyle.FixedSingle;

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(80, 80, 80);
            lblTitle.Location = new Point(15, 18);
            lblTitle.Size = new Size(240, 30);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblValue.ForeColor = Color.FromArgb(45, 32, 26);
            lblValue.Location = new Point(15, 58);
            lblValue.Size = new Size(240, 50);

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblValue);
            this.Controls.Add(panel);

            return lblValue;
        }

        private void LoadThongKe()
        {
            try
            {
                decimal doanhThu = ExecuteDecimal(@"
                    SELECT ISNULL(SUM(TotalAmount), 0)
                    FROM Invoices
                    WHERE CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE)");

                int soHoaDon = ExecuteInt(@"
                    SELECT COUNT(*)
                    FROM Invoices
                    WHERE CAST(CreatedDate AS DATE) = CAST(GETDATE() AS DATE)");

                int soLy = ExecuteInt(@"
                    SELECT ISNULL(SUM(d.Quantity), 0)
                    FROM InvoiceDetails d
                    INNER JOIN Invoices i ON d.InvoiceId = i.InvoiceId
                    LEFT JOIN Products p ON d.ProductName = p.Name
                    WHERE CAST(i.CreatedDate AS DATE) = CAST(GETDATE() AS DATE)
                      AND ISNULL(p.Category, N'Khác') NOT IN (N'Đồ ăn', N'Bánh ngọt')");

                decimal trungBinh = soHoaDon == 0 ? 0 : doanhThu / soHoaDon;

                lblDoanhThu.Text = doanhThu.ToString("N0") + "đ";
                lblSoLy.Text = soLy.ToString("N0") + " ly";
                lblSoHoaDon.Text = soHoaDon.ToString("N0");
                lblTrungBinh.Text = trungBinh.ToString("N0") + "đ";

                LoadTopMon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê:\n" + ex.Message);
            }
        }

        private void LoadTopMon()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"
                    SELECT TOP 10
                        d.ProductName AS [Tên món],
                        SUM(d.Quantity) AS [Số lượng bán],
                        SUM(d.LineTotal) AS [Doanh thu]
                    FROM InvoiceDetails d
                    INNER JOIN Invoices i ON d.InvoiceId = i.InvoiceId
                    WHERE CAST(i.CreatedDate AS DATE) = CAST(GETDATE() AS DATE)
                    GROUP BY d.ProductName
                    ORDER BY SUM(d.Quantity) DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTopMon.DataSource = dt;
            }
        }

        private decimal ExecuteDecimal(string sql)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        private int ExecuteInt(string sql)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}