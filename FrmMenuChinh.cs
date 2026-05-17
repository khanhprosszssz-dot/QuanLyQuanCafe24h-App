using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public class FrmMenuChinh : Form
    {
        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlContent;
        private Panel pnlLogo;

        private Label lblLogo;
        private Label lblSubtitle;
        private Label lblHeaderTitle;
        private Label lblUser;
        private Label lblClock;

        private Button btnTongQuan;
        private Button btnBanHang;
        private Button btnChamCa;
        private Button btnTinhLuong;
        private Button btnDangXuat;

        private Timer timer;

        private readonly Color MauNen = Color.FromArgb(245, 240, 235);
        private readonly Color MauNauDam = Color.FromArgb(58, 38, 28);
        private readonly Color MauNau = Color.FromArgb(89, 59, 42);
        private readonly Color MauCam = Color.FromArgb(216, 132, 61);
        private readonly Color MauTrang = Color.White;
        private readonly Color MauChu = Color.FromArgb(45, 32, 26);

        public FrmMenuChinh()
        {
            InitializeComponent();
            OpenChildForm(new FrmDashboard(), "Tổng quan hệ thống");
        }

        private void InitializeComponent()
        {
            this.Text = "Cafe 24h - Hệ thống quản lý chuyên nghiệp";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = MauNen;
            this.MinimumSize = new Size(1200, 720);

            // =========================
            // SIDEBAR
            // =========================
            pnlSidebar = new Panel();
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 270;
            pnlSidebar.BackColor = MauNauDam;

            pnlLogo = new Panel();
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Height = 145;
            pnlLogo.BackColor = MauNauDam;

            lblLogo = new Label();
            lblLogo.Text = "☕ CAFE 24H";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Location = new Point(0, 25);
            lblLogo.Size = new Size(270, 45);

            lblSubtitle = new Label();
            lblSubtitle.Text = "Coffee Shop Management";
            lblSubtitle.ForeColor = Color.FromArgb(220, 200, 180);
            lblSubtitle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.Location = new Point(0, 72);
            lblSubtitle.Size = new Size(270, 30);

            pnlLogo.Controls.Add(lblLogo);
            pnlLogo.Controls.Add(lblSubtitle);

            btnTongQuan = CreateMenuButton("  Tổng quan", "📊", 165);
            btnBanHang = CreateMenuButton("  Bán hàng", "🧾", 225);
            btnChamCa = CreateMenuButton("  Chấm ca", "⏱", 285);
            btnTinhLuong = CreateMenuButton("  Tính lương", "💰", 345);
            btnDangXuat = CreateMenuButton("  Đăng xuất", "🚪", 430);

            btnTongQuan.Click += (s, e) =>
            {
                SetActiveButton(btnTongQuan);
                OpenChildForm(new FrmDashboard(), "Tổng quan hệ thống");
            };

            btnBanHang.Click += (s, e) =>
            {
                SetActiveButton(btnBanHang);
                OpenChildForm(new FrmBanHang(), "Bán hàng");
            };

            btnChamCa.Click += (s, e) =>
            {
                SetActiveButton(btnChamCa);
                OpenChildForm(new FrmChamCa(), "Chấm ca nhân viên");
            };

            btnTinhLuong.Click += (s, e) =>
            {
                SetActiveButton(btnTinhLuong);
                OpenChildForm(new FrmTinhLuong(), "Tính lương nhân viên");
            };

            btnDangXuat.Click += BtnDangXuat_Click;

            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Controls.Add(btnTongQuan);
            pnlSidebar.Controls.Add(btnBanHang);
            pnlSidebar.Controls.Add(btnChamCa);
            pnlSidebar.Controls.Add(btnTinhLuong);
            pnlSidebar.Controls.Add(btnDangXuat);

            // =========================
            // HEADER
            // =========================
            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 82;
            pnlHeader.BackColor = MauTrang;
            pnlHeader.Padding = new Padding(25, 0, 25, 0);

            lblHeaderTitle = new Label();
            lblHeaderTitle.Text = "Tổng quan hệ thống";
            lblHeaderTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblHeaderTitle.ForeColor = MauChu;
            lblHeaderTitle.Location = new Point(30, 12);
            lblHeaderTitle.Size = new Size(500, 35);

            lblUser = new Label();
            lblUser.Text = "Nhân viên: " + Session.HoTen + "  |  " + Session.VaiTro;
            lblUser.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblUser.ForeColor = Color.FromArgb(100, 100, 100);
            lblUser.Location = new Point(33, 48);
            lblUser.Size = new Size(600, 25);

            lblClock = new Label();
            lblClock.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblClock.ForeColor = MauCam;
            lblClock.TextAlign = ContentAlignment.MiddleRight;
            lblClock.Dock = DockStyle.Right;
            lblClock.Width = 320;

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(lblClock);

            // =========================
            // CONTENT
            // =========================
            pnlContent = new Panel();
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = MauNen;
            pnlContent.Padding = new Padding(18);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();

            SetActiveButton(btnTongQuan);
            Timer_Tick(null, null);
        }

        private Button CreateMenuButton(string text, string icon, int top)
        {
            Button btn = new Button();

            btn.Text = icon + text;
            btn.Left = 18;
            btn.Top = top;
            btn.Width = 232;
            btn.Height = 48;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = MauNau;
            btn.ForeColor = Color.White;

            btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(16, 0, 0, 0);

            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) =>
            {
                if (btn.BackColor != MauCam)
                    btn.BackColor = Color.FromArgb(110, 74, 52);
            };

            btn.MouseLeave += (s, e) =>
            {
                if (btn.BackColor != MauCam)
                    btn.BackColor = MauNau;
            };

            return btn;
        }

        private void SetActiveButton(Button activeButton)
        {
            Button[] buttons =
            {
                btnTongQuan,
                btnBanHang,
                btnChamCa,
                btnTinhLuong
            };

            foreach (Button btn in buttons)
            {
                btn.BackColor = MauNau;
                btn.ForeColor = Color.White;
            }

            activeButton.BackColor = MauCam;
            activeButton.ForeColor = Color.White;
        }

        private void OpenChildForm(Form child, string title)
        {
            pnlContent.Controls.Clear();

            lblHeaderTitle.Text = title;

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            child.WindowState = FormWindowState.Normal;
            child.BackColor = MauNen;

            pnlContent.Controls.Add(child);
            child.Show();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Session.Clear();
                this.Hide();

                using (FrmLogin login = new FrmLogin())
                {
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        FrmMenuChinh menu = new FrmMenuChinh();
                        menu.ShowDialog();
                    }
                }

                this.Close();
            }
        }
    }
}