namespace QuanLyQuanCafe
{
    partial class FrmChonBan
    {
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

        private void InitializeComponent()
        {
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(400, 291);
            this.flowLayoutPanel1.TabIndex = 0;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // FrmChonBan
            // 
            this.ClientSize = new System.Drawing.Size(400, 291);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "FrmChonBan";
            this.Text = "Chọn bàn";
            this.ResumeLayout(false);

        }
    }
}