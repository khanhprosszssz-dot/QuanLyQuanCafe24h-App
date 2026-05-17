using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class FrmBanHang : Form
    {
        private readonly string connStr =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=QuanLyCafe;
              Integrated Security=True";

        class Product
        {
            public int Id;
            public string Name;
            public int Price;
            public string Category;
            public string Image;
        }

        class ProductOrder
        {
            public int ProductId;
            public string Name;
            public int Qty;
            public int Price;

            public int Total
            {
                get { return Qty * Price; }
            }
        }

        class TableCafe
        {
            public string Name;
            public List<ProductOrder> Orders = new List<ProductOrder>();
        }

        List<Product> products = new List<Product>();
        List<TableCafe> tables = new List<TableCafe>();

        TableCafe currentTable;
        string currentCategory = "Tất cả";

        decimal serviceFeePercent = 0.05m;
        decimal taxPercent = 0.10m;
        decimal discount = 0m;

        public FrmBanHang()
        {
            InitializeComponent();
            this.Text = "Quản lý quán Cafe 24h - Nhân viên: " + Session.HoTen + " - " + Session.VaiTro;
            SetupGrid();
            BindEvents();

            LoadTables();
            LoadProducts();

            currentTable = tables[0];

            RenderCategories();
            RenderTables();
            RenderProducts();
            LoadBillFromTable();
        }

        private void SetupGrid()
        {
            dgvBill.AllowUserToAddRows = false;
            dgvBill.AllowUserToDeleteRows = false;
            dgvBill.RowHeadersVisible = false;
            dgvBill.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBill.MultiSelect = false;
            dgvBill.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            colTen.ReadOnly = true;
            colGia.ReadOnly = true;
            colThanhTien.ReadOnly = true;
            colSL.ReadOnly = false;
        }

        private void BindEvents()
        {
            btnThanhToan.Click += btnThanhToan_Click;
            btnChuyenBan.Click += btnChuyenBan_Click;
            btnGhepBan.Click += btnGhepBan_Click;
            btnLuu.Click += btnLuu_Click;
            btnIn.Click += btnIn_Click;
            btnInBep.Click += btnInBep_Click;

            dgvBill.CellEndEdit += dgvBill_CellEndEdit;
            dgvBill.KeyDown += dgvBill_KeyDown;
        }

        private void LoadTables()
        {
            tables.Clear();

            for (int i = 1; i <= 10; i++)
            {
                tables.Add(new TableCafe
                {
                    Name = "Bàn " + i,
                    Orders = new List<ProductOrder>()
                });
            }
        }

        private void LoadProducts()
        {
            products.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string query = "SELECT Id, Name, Price, Category, [Image] FROM Products ORDER BY Category, Name";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                Price = Convert.ToInt32(reader["Price"]),
                                Category = reader["Category"].ToString(),
                                Image = reader["Image"].ToString()
                            });
                        }
                    }
                }

                if (products.Count == 0)
                {
                    LoadSampleProducts();
                }
            }
            catch
            {
                LoadSampleProducts();
                MessageBox.Show(
                    "Không kết nối được database nên chương trình đang dùng dữ liệu mẫu trong code.\n" +
                    "Muốn dùng database thì hãy chạy script SQL ở cuối.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void LoadSampleProducts()
        {
            products.Clear();

            AddProduct(1, "Cafe đen", 15000, "Cafe", @"Images\cafeden.jpg");
            AddProduct(2, "Cafe sữa", 20000, "Cafe", @"Images\cafesua.jpg");
            AddProduct(3, "Bạc xỉu", 22000, "Cafe", @"Images\bacxiu.jpg");
            AddProduct(4, "Cafe muối", 25000, "Cafe", @"Images\cafemuoi.jpg");
            AddProduct(5, "Cafe dừa", 28000, "Cafe", @"Images\cafedua.jpg");
            AddProduct(6, "Americano", 30000, "Cafe", @"Images\americano.jpg");
            AddProduct(7, "Latte", 35000, "Cafe", @"Images\latte.jpg");
            AddProduct(8, "Cappuccino", 35000, "Cafe", @"Images\cappuccino.jpg");
            AddProduct(9, "Espresso", 28000, "Cafe", @"Images\espresso.jpg");
            AddProduct(10, "Mocha", 38000, "Cafe", @"Images\mocha.jpg");

            AddProduct(11, "Trà đào", 25000, "Trà", @"Images\tradao.jpg");
            AddProduct(12, "Trà chanh", 17000, "Trà", @"Images\trachanh.jpg");
            AddProduct(13, "Trà vải", 23000, "Trà", @"Images\travai.jpg");
            AddProduct(14, "Trà tắc", 18000, "Trà", @"Images\tratac.jpg");
            AddProduct(15, "Trà sữa truyền thống", 28000, "Trà", @"Images\trasuatruyenthong.jpg");
            AddProduct(16, "Trà sữa thái xanh", 30000, "Trà", @"Images\trasuathaixanh.jpg");
            AddProduct(17, "Trà sữa socola", 32000, "Trà", @"Images\trasuasocola.jpg");
            AddProduct(18, "Trà sữa matcha", 35000, "Trà", @"Images\trasuamatcha.jpg");
            AddProduct(19, "Trà sen vàng", 35000, "Trà", @"Images\trasenvang.jpg");
            AddProduct(20, "Trà dâu", 28000, "Trà", @"Images\tradau.jpg");

            AddProduct(21, "Sinh tố bơ", 25000, "Sinh tố", @"Images\sinhtobo.jpg");
            AddProduct(22, "Sinh tố dâu", 26000, "Sinh tố", @"Images\sinhtodau.jpg");
            AddProduct(23, "Sinh tố xoài", 26000, "Sinh tố", @"Images\sinhtoxoai.jpg");
            AddProduct(24, "Sinh tố mãng cầu", 28000, "Sinh tố", @"Images\sinhtomangcau.jpg");
            AddProduct(25, "Sinh tố sapoche", 28000, "Sinh tố", @"Images\sinhtosapoche.jpg");
            AddProduct(26, "Sinh tố chuối", 25000, "Sinh tố", @"Images\sinhtochuoi.jpg");
            AddProduct(27, "Sinh tố dưa hấu", 25000, "Sinh tố", @"Images\sinhtoduahau.jpg");
            AddProduct(28, "Sinh tố việt quất", 35000, "Sinh tố", @"Images\sinhtovietquat.jpg");

            AddProduct(29, "Nước cam", 20000, "Nước ép", @"Images\nuoccam.jpg");
            AddProduct(30, "Nước ép táo", 22000, "Nước ép", @"Images\nuoceptao.jpg");
            AddProduct(31, "Nước ép cà rốt", 22000, "Nước ép", @"Images\nuocepcarot.jpg");
            AddProduct(32, "Nước ép dưa hấu", 22000, "Nước ép", @"Images\nuocepduahau.jpg");
            AddProduct(33, "Nước ép thơm", 23000, "Nước ép", @"Images\nuocepthom.jpg");
            AddProduct(34, "Nước ép ổi", 23000, "Nước ép", @"Images\nuocepoi.jpg");
            AddProduct(35, "Nước ép chanh dây", 25000, "Nước ép", @"Images\nuocepchanhday.jpg");
            AddProduct(36, "Nước ép cần tây", 30000, "Nước ép", @"Images\nuocepcantay.jpg");

            AddProduct(37, "Matcha đá xay", 38000, "Đá xay", @"Images\matchadaxay.jpg");
            AddProduct(38, "Socola đá xay", 38000, "Đá xay", @"Images\socoladaxay.jpg");
            AddProduct(39, "Cookie đá xay", 40000, "Đá xay", @"Images\cookiedaxay.jpg");
            AddProduct(40, "Caramel đá xay", 40000, "Đá xay", @"Images\carameldaxay.jpg");
            AddProduct(41, "Việt quất đá xay", 42000, "Đá xay", @"Images\vietquatdaxay.jpg");
            AddProduct(42, "Dâu đá xay", 40000, "Đá xay", @"Images\daudaxay.jpg");

            AddProduct(43, "Bánh mì trứng", 20000, "Đồ ăn", @"Images\banhmitrung.jpg");
            AddProduct(44, "Bánh mì thịt", 25000, "Đồ ăn", @"Images\banhmithit.jpg");
            AddProduct(45, "Mì xào bò", 35000, "Đồ ăn", @"Images\mixaobo.jpg");
            AddProduct(46, "Mì xào hải sản", 40000, "Đồ ăn", @"Images\mixaohaisan.jpg");
            AddProduct(47, "Cơm chiên trứng", 35000, "Đồ ăn", @"Images\comchientrung.jpg");
            AddProduct(48, "Cơm chiên hải sản", 45000, "Đồ ăn", @"Images\comchienhaisan.jpg");
            AddProduct(49, "Khoai tây chiên", 30000, "Đồ ăn", @"Images\khoaitaychien.jpg");
            AddProduct(50, "Xúc xích chiên", 25000, "Đồ ăn", @"Images\xucxichchien.jpg");
            AddProduct(51, "Cá viên chiên", 25000, "Đồ ăn", @"Images\cavienchien.jpg");
            AddProduct(52, "Gà rán", 40000, "Đồ ăn", @"Images\garan.jpg");

            AddProduct(53, "Bánh flan", 15000, "Bánh ngọt", @"Images\banhflan.jpg");
            AddProduct(54, "Bánh tiramisu", 35000, "Bánh ngọt", @"Images\tiramisu.jpg");
            AddProduct(55, "Bánh su kem", 25000, "Bánh ngọt", @"Images\sukem.jpg");
            AddProduct(56, "Bánh cheesecake", 40000, "Bánh ngọt", @"Images\cheesecake.jpg");
            AddProduct(57, "Bánh brownie", 35000, "Bánh ngọt", @"Images\brownie.jpg");
            AddProduct(58, "Bánh croissant", 30000, "Bánh ngọt", @"Images\croissant.jpg");

            AddProduct(59, "Pepsi", 15000, "Khác", @"Images\pepsi.jpg");
            AddProduct(60, "Coca", 15000, "Khác", @"Images\coca.jpg");
            AddProduct(61, "7Up", 15000, "Khác", @"Images\7up.jpg");
            AddProduct(62, "Redbull", 18000, "Khác", @"Images\redbull.jpg");
            AddProduct(63, "Sting dâu", 15000, "Khác", @"Images\stingdau.jpg");
            AddProduct(64, "Aquafina", 10000, "Khác", @"Images\aquafina.jpg");
        }

        private void AddProduct(int id, string name, int price, string category, string image)
        {
            products.Add(new Product
            {
                Id = id,
                Name = name,
                Price = price,
                Category = category,
                Image = image
            });
        }

        private void RenderCategories()
        {
            pnlCategory.Controls.Clear();

            List<string> categories = new List<string>
            {
                "Tất cả",
                "Cafe",
                "Trà",
                "Sinh tố",
                "Nước ép",
                "Đá xay",
                "Đồ ăn",
                "Bánh ngọt",
                "Khác"
            };

            foreach (string c in products.Select(x => x.Category).Distinct())
            {
                if (!categories.Contains(c))
                    categories.Add(c);
            }

            foreach (string category in categories)
            {
                Button btn = new Button();
                btn.Text = category;
                btn.Width = 115;
                btn.Height = 38;
                btn.Margin = new Padding(6);
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btn.BackColor = category == currentCategory
                    ? Color.FromArgb(255, 210, 120)
                    : Color.White;

                btn.Click += (s, e) =>
                {
                    currentCategory = category;
                    RenderCategories();
                    RenderProducts();
                };

                pnlCategory.Controls.Add(btn);
            }
        }

        private void RenderProducts()
        {
            pnlProducts.Controls.Clear();

            IEnumerable<Product> list = products;

            if (currentCategory != "Tất cả")
            {
                list = list.Where(x => x.Category == currentCategory);
            }

            foreach (Product p in list)
            {
                Button btn = new Button();

                btn.Width = 155;
                btn.Height = 155;
                btn.Margin = new Padding(8);
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = Color.White;
                btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btn.TextAlign = ContentAlignment.BottomCenter;
                btn.ImageAlign = ContentAlignment.TopCenter;
                btn.TextImageRelation = TextImageRelation.ImageAboveText;
                btn.Text = p.Name + Environment.NewLine + p.Price.ToString("N0") + "đ";

                Image img = LoadProductImage(p);
                if (img != null)
                {
                    btn.Image = img;
                }

                btn.Click += (s, e) =>
                {
                    AddToTable(p);
                };

                pnlProducts.Controls.Add(btn);
            }
        }

        private Image LoadProductImage(Product p)
        {
            string imagePath = ResolveImagePath(p.Image);

            if (imagePath != null && File.Exists(imagePath))
            {
                try
                {
                    using (Image img = Image.FromFile(imagePath))
                    {
                        return new Bitmap(img, new Size(85, 85));
                    }
                }
                catch
                {
                    return CreateNoImageBitmap(p.Name);
                }
            }

            return CreateNoImageBitmap(p.Name);
        }

        private string ResolveImagePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            if (Path.IsPathRooted(path))
            {
                if (File.Exists(path))
                    return path;

                return null;
            }

            string dir = Application.StartupPath;

            for (int i = 0; i < 6; i++)
            {
                string candidate = Path.Combine(dir, path);

                if (File.Exists(candidate))
                    return candidate;

                DirectoryInfo parent = Directory.GetParent(dir);
                if (parent == null)
                    break;

                dir = parent.FullName;
            }

            return null;
        }

        private Image CreateNoImageBitmap(string text)
        {
            Bitmap bmp = new Bitmap(85, 85);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(235, 235, 235));

                using (Pen pen = new Pen(Color.Gray))
                {
                    g.DrawRectangle(pen, 0, 0, 84, 84);
                }

                string shortText = "NO\nIMG";

                using (Font font = new Font("Segoe UI", 9, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.Gray))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;

                    g.DrawString(shortText, font, brush, new RectangleF(0, 0, 85, 85), sf);
                }
            }

            return bmp;
        }

        private void RenderTables()
        {
            pnlTables.Controls.Clear();

            foreach (TableCafe table in tables)
            {
                Button btn = new Button();

                btn.Width = 95;
                btn.Height = 62;
                btn.Margin = new Padding(8);
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);

                int qty = table.Orders.Sum(x => x.Qty);

                btn.Text = table.Name;
                if (qty > 0)
                    btn.Text += Environment.NewLine + qty + " món";

                if (table == currentTable)
                    btn.BackColor = Color.DeepSkyBlue;
                else if (table.Orders.Count > 0)
                    btn.BackColor = Color.Orange;
                else
                    btn.BackColor = Color.LightGreen;

                btn.Click += (s, e) =>
                {
                    currentTable = table;
                    LoadBillFromTable();
                    RenderTables();
                };

                pnlTables.Controls.Add(btn);
            }
        }

        private void AddToTable(Product p)
        {
            ProductOrder order = currentTable.Orders.FirstOrDefault(x => x.ProductId == p.Id);

            if (order != null)
            {
                order.Qty++;
            }
            else
            {
                currentTable.Orders.Add(new ProductOrder
                {
                    ProductId = p.Id,
                    Name = p.Name,
                    Qty = 1,
                    Price = p.Price
                });
            }

            LoadBillFromTable();
            RenderTables();
        }

        private void LoadBillFromTable()
        {
            dgvBill.Rows.Clear();

            foreach (ProductOrder item in currentTable.Orders)
            {
                dgvBill.Rows.Add(
                    item.Name,
                    item.Qty,
                    item.Price.ToString("N0"),
                    item.Total.ToString("N0")
                );
            }

            lblBan.Text = "Đang chọn: " + currentTable.Name;

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal subTotal = currentTable.Orders.Sum(x => x.Total);
            decimal serviceFee = subTotal * serviceFeePercent;
            decimal tax = subTotal * taxPercent;
            decimal finalTotal = subTotal + serviceFee + tax - discount;

            lblTotal.Text =
                "Tạm tính: " + subTotal.ToString("N0") + "đ" + Environment.NewLine +
                "Phí dịch vụ 5%: " + serviceFee.ToString("N0") + "đ" + Environment.NewLine +
                "VAT 10%: " + tax.ToString("N0") + "đ" + Environment.NewLine +
                "Giảm giá: " + discount.ToString("N0") + "đ" + Environment.NewLine +
                "Tổng cộng: " + finalTotal.ToString("N0") + "đ";
        }

        private void dgvBill_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 1)
                return;

            string name = dgvBill.Rows[e.RowIndex].Cells[0].Value?.ToString();

            if (string.IsNullOrWhiteSpace(name))
                return;

            int qty;

            if (!int.TryParse(dgvBill.Rows[e.RowIndex].Cells[1].Value?.ToString(), out qty))
            {
                qty = 1;
            }

            ProductOrder order = currentTable.Orders.FirstOrDefault(x => x.Name == name);

            if (order == null)
                return;

            if (qty <= 0)
            {
                currentTable.Orders.Remove(order);
            }
            else
            {
                order.Qty = qty;
            }

            LoadBillFromTable();
            RenderTables();
        }

        private void dgvBill_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                DeleteSelectedItem();
            }
        }

        private void DeleteSelectedItem()
        {
            if (dgvBill.CurrentRow == null)
                return;

            string name = dgvBill.CurrentRow.Cells[0].Value?.ToString();

            if (string.IsNullOrWhiteSpace(name))
                return;

            ProductOrder order = currentTable.Orders.FirstOrDefault(x => x.Name == name);

            if (order != null)
            {
                currentTable.Orders.Remove(order);
                LoadBillFromTable();
                RenderTables();
            }
        }

        private TableCafe ShowTablePicker(string title)
        {
            Form f = new Form();
            f.Text = title;
            f.StartPosition = FormStartPosition.CenterParent;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ClientSize = new Size(280, 150);

            Label lbl = new Label();
            lbl.Text = "Chọn bàn:";
            lbl.Left = 20;
            lbl.Top = 20;
            lbl.AutoSize = true;

            ComboBox cbo = new ComboBox();
            cbo.Left = 20;
            cbo.Top = 45;
            cbo.Width = 230;
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;

            foreach (TableCafe table in tables)
            {
                cbo.Items.Add(table.Name);
            }

            cbo.SelectedIndex = 0;

            Button btnOk = new Button();
            btnOk.Text = "OK";
            btnOk.Left = 45;
            btnOk.Top = 95;
            btnOk.Width = 80;
            btnOk.DialogResult = DialogResult.OK;

            Button btnCancel = new Button();
            btnCancel.Text = "Hủy";
            btnCancel.Left = 145;
            btnCancel.Top = 95;
            btnCancel.Width = 80;
            btnCancel.DialogResult = DialogResult.Cancel;

            f.Controls.Add(lbl);
            f.Controls.Add(cbo);
            f.Controls.Add(btnOk);
            f.Controls.Add(btnCancel);

            f.AcceptButton = btnOk;
            f.CancelButton = btnCancel;

            DialogResult result = f.ShowDialog();

            if (result == DialogResult.OK)
            {
                string selectedName = cbo.SelectedItem.ToString();
                return tables.FirstOrDefault(x => x.Name == selectedName);
            }

            return null;
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            if (currentTable.Orders.Count == 0)
            {
                MessageBox.Show("Bàn hiện tại chưa có món để chuyển.");
                return;
            }

            TableCafe source = currentTable;
            TableCafe target = ShowTablePicker("Chuyển bàn");

            if (target == null)
                return;

            if (target == source)
            {
                MessageBox.Show("Không thể chuyển sang chính bàn hiện tại.");
                return;
            }

            if (target.Orders.Count > 0)
            {
                MessageBox.Show("Bàn đích đang có món. Muốn nhập chung thì dùng chức năng Ghép bàn.");
                return;
            }

            target.Orders = source.Orders;
            source.Orders = new List<ProductOrder>();

            currentTable = target;

            LoadBillFromTable();
            RenderTables();

            MessageBox.Show("Chuyển bàn thành công.");
        }

        private void btnGhepBan_Click(object sender, EventArgs e)
        {
            if (currentTable.Orders.Count == 0)
            {
                MessageBox.Show("Bàn hiện tại chưa có món để ghép.");
                return;
            }

            TableCafe source = currentTable;
            TableCafe target = ShowTablePicker("Ghép bàn");

            if (target == null)
                return;

            if (target == source)
            {
                MessageBox.Show("Không thể ghép chính bàn hiện tại.");
                return;
            }

            MergeTables(source, target);

            currentTable = target;

            LoadBillFromTable();
            RenderTables();

            MessageBox.Show("Ghép bàn thành công.");
        }

        private void MergeTables(TableCafe source, TableCafe target)
        {
            List<ProductOrder> sourceList = source.Orders;
            List<ProductOrder> targetList = target.Orders;

            if (object.ReferenceEquals(sourceList, targetList))
            {
                MessageBox.Show("Hai bàn này đã ghép chung bill rồi.");
                return;
            }

            foreach (ProductOrder item in sourceList)
            {
                ProductOrder existed = targetList.FirstOrDefault(x => x.ProductId == item.ProductId);

                if (existed != null)
                {
                    existed.Qty += item.Qty;
                }
                else
                {
                    targetList.Add(new ProductOrder
                    {
                        ProductId = item.ProductId,
                        Name = item.Name,
                        Qty = item.Qty,
                        Price = item.Price
                    });
                }
            }

            foreach (TableCafe table in tables)
            {
                if (object.ReferenceEquals(table.Orders, sourceList))
                {
                    table.Orders = targetList;
                }
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (currentTable.Orders.Count == 0)
            {
                MessageBox.Show("Chưa có món để thanh toán.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Thanh toán cho " + currentTable.Name + "?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            int invoiceId = SaveInvoiceToDatabase();
            string file = CreateBillFile(false, invoiceId);

            List<ProductOrder> paidList = currentTable.Orders;

            foreach (TableCafe table in tables)
            {
                if (object.ReferenceEquals(table.Orders, paidList))
                {
                    table.Orders = new List<ProductOrder>();
                }
            }

            LoadBillFromTable();
            RenderTables();

            MessageBox.Show("Thanh toán thành công.\nFile hóa đơn: " + file);
        }

        private int SaveInvoiceToDatabase()
        {
            try
            {
                decimal subTotal = currentTable.Orders.Sum(x => x.Total);
                decimal serviceFee = subTotal * serviceFeePercent;
                decimal tax = subTotal * taxPercent;
                decimal finalTotal = subTotal + serviceFee + tax - discount;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    SqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        string sqlInvoice = @"
                            INSERT INTO Invoices(TableName, CreatedDate, SubTotal, ServiceFee, Tax, Discount, TotalAmount)
                            VALUES(@TableName, GETDATE(), @SubTotal, @ServiceFee, @Tax, @Discount, @TotalAmount);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int invoiceId;

                        using (SqlCommand cmd = new SqlCommand(sqlInvoice, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@TableName", currentTable.Name);
                            cmd.Parameters.AddWithValue("@SubTotal", subTotal);
                            cmd.Parameters.AddWithValue("@ServiceFee", serviceFee);
                            cmd.Parameters.AddWithValue("@Tax", tax);
                            cmd.Parameters.AddWithValue("@Discount", discount);
                            cmd.Parameters.AddWithValue("@TotalAmount", finalTotal);

                            invoiceId = (int)cmd.ExecuteScalar();
                        }

                        string sqlDetail = @"
                            INSERT INTO InvoiceDetails(InvoiceId, ProductName, Quantity, UnitPrice, LineTotal)
                            VALUES(@InvoiceId, @ProductName, @Quantity, @UnitPrice, @LineTotal);";

                        foreach (ProductOrder item in currentTable.Orders)
                        {
                            using (SqlCommand cmd = new SqlCommand(sqlDetail, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                                cmd.Parameters.AddWithValue("@ProductName", item.Name);
                                cmd.Parameters.AddWithValue("@Quantity", item.Qty);
                                cmd.Parameters.AddWithValue("@UnitPrice", item.Price);
                                cmd.Parameters.AddWithValue("@LineTotal", item.Total);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();

                        return invoiceId;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (currentTable.Orders.Count == 0)
            {
                MessageBox.Show("Chưa có bill để lưu.");
                return;
            }

            string file = CreateBillFile(false, 0);
            MessageBox.Show("Đã lưu bill.\nFile: " + file);
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (currentTable.Orders.Count == 0)
            {
                MessageBox.Show("Chưa có bill để in.");
                return;
            }

            string file = CreateBillFile(false, 0);
            MessageBox.Show("Đã xuất hóa đơn.\nFile: " + file);
        }

        private void btnInBep_Click(object sender, EventArgs e)
        {
            if (currentTable.Orders.Count == 0)
            {
                MessageBox.Show("Chưa có món để in bếp.");
                return;
            }

            string file = CreateBillFile(true, 0);
            MessageBox.Show("Đã xuất phiếu bếp.\nFile: " + file);
        }

        private string CreateBillFile(bool kitchenOnly, int invoiceId)
        {
            string folder = Path.Combine(Application.StartupPath, "HoaDon");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName;

            if (kitchenOnly)
                fileName = "PhieuBep_" + currentTable.Name.Replace(" ", "") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            else
                fileName = "HoaDon_" + currentTable.Name.Replace(" ", "") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";

            string path = Path.Combine(folder, fileName);

            File.WriteAllText(path, BuildBillContent(kitchenOnly, invoiceId), Encoding.UTF8);

            return path;
        }

        private string BuildBillContent(bool kitchenOnly, int invoiceId)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("========== QUÁN CAFE 24H ==========");
            sb.AppendLine(kitchenOnly ? "PHIẾU BẾP" : "HÓA ĐƠN THANH TOÁN");

            if (!kitchenOnly)
            {
                sb.AppendLine("Mã hóa đơn: " + (invoiceId == 0 ? "TẠM" : invoiceId.ToString()));
            }

            sb.AppendLine("Bàn: " + currentTable.Name);
            sb.AppendLine("Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            sb.AppendLine("-----------------------------------");

            if (kitchenOnly)
            {
                foreach (ProductOrder item in currentTable.Orders)
                {
                    sb.AppendLine(item.Name + " x " + item.Qty);
                }
            }
            else
            {
                sb.AppendLine(string.Format("{0,-22}{1,4}{2,12}", "Tên món", "SL", "T.Tiền"));
                sb.AppendLine("-----------------------------------");

                foreach (ProductOrder item in currentTable.Orders)
                {
                    string name = item.Name;

                    if (name.Length > 22)
                        name = name.Substring(0, 22);

                    sb.AppendLine(string.Format("{0,-22}{1,4}{2,12}",
                        name,
                        item.Qty,
                        item.Total.ToString("N0")));
                }

                sb.AppendLine("-----------------------------------");

                decimal subTotal = currentTable.Orders.Sum(x => x.Total);
                decimal serviceFee = subTotal * serviceFeePercent;
                decimal tax = subTotal * taxPercent;
                decimal finalTotal = subTotal + serviceFee + tax - discount;

                sb.AppendLine("Tạm tính     : " + subTotal.ToString("N0") + "đ");
                sb.AppendLine("Phí dịch vụ  : " + serviceFee.ToString("N0") + "đ");
                sb.AppendLine("VAT          : " + tax.ToString("N0") + "đ");
                sb.AppendLine("Giảm giá     : " + discount.ToString("N0") + "đ");
                sb.AppendLine("Tổng cộng    : " + finalTotal.ToString("N0") + "đ");
            }

            sb.AppendLine("===================================");
            sb.AppendLine("Cảm ơn quý khách!");

            return sb.ToString();
        }
    }
}