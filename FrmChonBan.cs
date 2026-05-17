using System;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class FrmChonBan : Form
    {
        public int SelectedTable = -1;

        public FrmChonBan()
        {
            InitializeComponent();

            for (int i = 1; i <= 10; i++)
            {
                Button btn = new Button();
                btn.Text = "Bàn " + i;
                btn.Width = 80;
                btn.Height = 60;

                int index = i;

                btn.Click += (s, e) =>
                {
                    SelectedTable = index;
                    this.Close();
                };

                flowLayoutPanel1.Controls.Add(btn);
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}