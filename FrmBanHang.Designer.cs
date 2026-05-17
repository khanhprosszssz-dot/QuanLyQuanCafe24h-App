namespace QuanLyQuanCafe
{
    partial class FrmBanHang
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.FlowLayoutPanel pnlTables;
        private System.Windows.Forms.FlowLayoutPanel pnlCategory;
        private System.Windows.Forms.FlowLayoutPanel pnlProducts;
        private System.Windows.Forms.DataGridView dgvBill;
        private System.Windows.Forms.Label lblBan;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnChuyenBan;
        private System.Windows.Forms.Button btnGhepBan;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnInBep;

        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnInBep = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnGhepBan = new System.Windows.Forms.Button();
            this.btnChuyenBan = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.dgvBill = new System.Windows.Forms.DataGridView();
            this.colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblBan = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.pnlProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCategory = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTables = new System.Windows.Forms.FlowLayoutPanel();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBill)).BeginInit();
            this.panelRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.Gainsboro;
            this.panelLeft.Controls.Add(this.lblTotal);
            this.panelLeft.Controls.Add(this.btnInBep);
            this.panelLeft.Controls.Add(this.btnIn);
            this.panelLeft.Controls.Add(this.btnLuu);
            this.panelLeft.Controls.Add(this.btnGhepBan);
            this.panelLeft.Controls.Add(this.btnChuyenBan);
            this.panelLeft.Controls.Add(this.btnThanhToan);
            this.panelLeft.Controls.Add(this.dgvBill);
            this.panelLeft.Controls.Add(this.lblBan);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(390, 761);
            this.panelLeft.TabIndex = 0;
            // 
            // lblTotal
            // 
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(12, 588);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(365, 130);
            this.lblTotal.TabIndex = 8;
            this.lblTotal.Text = "Tổng tiền";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnInBep
            // 
            this.btnInBep.BackColor = System.Drawing.Color.White;
            this.btnInBep.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnInBep.Location = new System.Drawing.Point(198, 542);
            this.btnInBep.Name = "btnInBep";
            this.btnInBep.Size = new System.Drawing.Size(179, 36);
            this.btnInBep.TabIndex = 7;
            this.btnInBep.Text = "In bếp";
            this.btnInBep.UseVisualStyleBackColor = false;
            // 
            // btnIn
            // 
            this.btnIn.BackColor = System.Drawing.Color.White;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnIn.Location = new System.Drawing.Point(12, 542);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(180, 36);
            this.btnIn.TabIndex = 6;
            this.btnIn.Text = "In hóa đơn";
            this.btnIn.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.White;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLuu.Location = new System.Drawing.Point(198, 500);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(179, 36);
            this.btnLuu.TabIndex = 5;
            this.btnLuu.Text = "Lưu bill";
            this.btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnGhepBan
            // 
            this.btnGhepBan.BackColor = System.Drawing.Color.White;
            this.btnGhepBan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGhepBan.Location = new System.Drawing.Point(12, 500);
            this.btnGhepBan.Name = "btnGhepBan";
            this.btnGhepBan.Size = new System.Drawing.Size(180, 36);
            this.btnGhepBan.TabIndex = 4;
            this.btnGhepBan.Text = "Ghép bàn";
            this.btnGhepBan.UseVisualStyleBackColor = false;
            // 
            // btnChuyenBan
            // 
            this.btnChuyenBan.BackColor = System.Drawing.Color.White;
            this.btnChuyenBan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnChuyenBan.Location = new System.Drawing.Point(198, 458);
            this.btnChuyenBan.Name = "btnChuyenBan";
            this.btnChuyenBan.Size = new System.Drawing.Size(179, 36);
            this.btnChuyenBan.TabIndex = 3;
            this.btnChuyenBan.Text = "Chuyển bàn";
            this.btnChuyenBan.UseVisualStyleBackColor = false;
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.BackColor = System.Drawing.Color.LightSalmon;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThanhToan.Location = new System.Drawing.Point(12, 458);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(180, 36);
            this.btnThanhToan.TabIndex = 2;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            // 
            // dgvBill
            // 
            this.dgvBill.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBill.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTen,
            this.colSL,
            this.colGia,
            this.colThanhTien});
            this.dgvBill.Location = new System.Drawing.Point(12, 52);
            this.dgvBill.Name = "dgvBill";
            this.dgvBill.Size = new System.Drawing.Size(365, 395);
            this.dgvBill.TabIndex = 1;
            // 
            // colTen
            // 
            this.colTen.HeaderText = "Tên món";
            this.colTen.Name = "colTen";
            // 
            // colSL
            // 
            this.colSL.HeaderText = "SL";
            this.colSL.Name = "colSL";
            // 
            // colGia
            // 
            this.colGia.HeaderText = "Giá";
            this.colGia.Name = "colGia";
            // 
            // colThanhTien
            // 
            this.colThanhTien.HeaderText = "T.Tiền";
            this.colThanhTien.Name = "colThanhTien";
            // 
            // lblBan
            // 
            this.lblBan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBan.Location = new System.Drawing.Point(12, 12);
            this.lblBan.Name = "lblBan";
            this.lblBan.Size = new System.Drawing.Size(365, 30);
            this.lblBan.TabIndex = 0;
            this.lblBan.Text = "Đang chọn: Bàn 1";
            this.lblBan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.pnlProducts);
            this.panelRight.Controls.Add(this.pnlCategory);
            this.panelRight.Controls.Add(this.pnlTables);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(390, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(1114, 761);
            this.panelRight.TabIndex = 1;
            // 
            // pnlProducts
            // 
            this.pnlProducts.AutoScroll = true;
            this.pnlProducts.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProducts.Location = new System.Drawing.Point(0, 150);
            this.pnlProducts.Name = "pnlProducts";
            this.pnlProducts.Padding = new System.Windows.Forms.Padding(10);
            this.pnlProducts.Size = new System.Drawing.Size(1114, 611);
            this.pnlProducts.TabIndex = 2;
            // 
            // pnlCategory
            // 
            this.pnlCategory.BackColor = System.Drawing.Color.Silver;
            this.pnlCategory.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCategory.Location = new System.Drawing.Point(0, 90);
            this.pnlCategory.Name = "pnlCategory";
            this.pnlCategory.Padding = new System.Windows.Forms.Padding(8);
            this.pnlCategory.Size = new System.Drawing.Size(1114, 60);
            this.pnlCategory.TabIndex = 1;
            // 
            // pnlTables
            // 
            this.pnlTables.BackColor = System.Drawing.Color.LightGray;
            this.pnlTables.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTables.Location = new System.Drawing.Point(0, 0);
            this.pnlTables.Name = "pnlTables";
            this.pnlTables.Padding = new System.Windows.Forms.Padding(10);
            this.pnlTables.Size = new System.Drawing.Size(1114, 90);
            this.pnlTables.TabIndex = 0;
            // 
            // FrmBanHang
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1504, 761);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Name = "FrmBanHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý quán Cafe 24h";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBill)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}