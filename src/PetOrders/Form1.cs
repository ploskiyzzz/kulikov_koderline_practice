
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PetOrders
{
    public partial class Form1 : Form
    {
        private bool isLoading;
        private bool isOrderCreationMode;
        private UserInfo currentUser = null;
        private readonly List<CartItem> cart = new List<CartItem>();
        private List<Image> productImages = new List<Image>();

        public Form1()
        {
            InitializeComponent();

            txtSearch.TextChanged += TxtSearch_TextChanged;
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;
            cmbSort.SelectedIndexChanged += CmbSort_SelectedIndexChanged;

            dgvProducts.CellFormatting += DgvProducts_CellFormatting;
            dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick;

            btnLogin.Click += BtnLogin_Click;
            btnCart.Click += BtnCart_Click;
            btnOrders.Click += BtnOrders_Click;

            FormClosed += Form1_FormClosed;
        }

        public Form1(UserInfo user, bool orderCreationMode) : this()
        {
            currentUser = user;
            isOrderCreationMode = orderCreationMode;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                isLoading = true;

                ConfigureGrid();

                cmbSort.Items.Clear();
                cmbSort.Items.Add("По умолчанию");
                cmbSort.Items.Add("Цена по возрастанию");
                cmbSort.Items.Add("Цена по убыванию");
                cmbSort.SelectedIndex = 0;

                LoadCategories();
                ApplyRole();
                UpdateCartButton();

                if (isOrderCreationMode)
                {
                    btnLogin.Visible = false;
                    btnOrders.Visible = false;
                    Text = "Добавление заказа";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
                return;
            }
            finally
            {
                isLoading = false;
            }

            LoadProducts();
        }

        private void ConfigureGrid()
        {
            dgvProducts.AutoGenerateColumns = true;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.MultiSelect = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(210, 246, 231);
            dgvProducts.RowTemplate.Height = 75;
        }

        private void LoadCategories()
        {
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.DataSource = Db.GetCategories();
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            if (isLoading || cmbCategory.SelectedValue == null)
                return;

            try
            {
                int categoryId;

                if (!int.TryParse(Convert.ToString(cmbCategory.SelectedValue), out categoryId))
                    return;

                DataTable products = Db.GetProducts(txtSearch.Text.Trim(), categoryId, cmbSort.SelectedIndex);
                products.Columns.Add("Photo", typeof(Image));

                List<Image> newImages = new List<Image>();

                foreach (DataRow row in products.Rows)
                {
                    Image photo = LoadProductImage(Convert.ToString(row["ImagePath"]));
                    row["Photo"] = photo;
                    newImages.Add(photo);
                }

                dgvProducts.DataSource = products;

                foreach (Image image in productImages)
                    image.Dispose();

                productImages = newImages;

                SetGridHeaders();
                UpdateCartButton();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки каталога");
            }
        }

        private void ApplyRole()
        {
            bool authorized = currentUser != null;

            bool staff = authorized && (currentUser.Role == "Менеджер" || currentUser.Role == "Администратор");

            lblUser.Text = authorized ? currentUser.Fio + " — " + currentUser.Role : "Гость";
            btnLogin.Text = authorized ? "Выйти" : "Войти";

            lblSearch.Visible = authorized;
            txtSearch.Visible = authorized;
            lblCategory.Visible = authorized;
            cmbCategory.Visible = authorized;
            lblSort.Visible = authorized;
            cmbSort.Visible = authorized;

            btnCart.Enabled = authorized;
            btnOrders.Visible = staff;
            btnOrders.Enabled = staff;
        }

        private void UpdateCartButton()
        {
            int count = 0;

            foreach (CartItem item in cart)
                count += item.Quantity;

            btnCart.Text = "Корзина: " + count;
        }

        private Image LoadProductImage(string path)
        {
            string fullPath = Path.Combine(Application.StartupPath, (path ?? "").Replace('/', Path.DirectorySeparatorChar));

            if (!File.Exists(fullPath))
                fullPath = Path.Combine(Application.StartupPath, "img", "products", "no-image.png");

            if (!File.Exists(fullPath))
                return new Bitmap(100, 100);

            using (Image source = Image.FromFile(fullPath))
                return new Bitmap(source);
        }

        private void SetGridHeaders()
        {
            SetHeader("Name", "Наименование");
            SetHeader("Category", "Категория");
            SetHeader("Manufacturer", "Производитель");
            SetHeader("Composition", "Состав");
            SetHeader("PriceWithDiscount", "Цена со скидкой");
            SetHeader("StockText", "Наличие");

            SetVisible("Id", false);
            SetVisible("Description", false);
            SetVisible("Price", false);
            SetVisible("ImagePath", false);
            SetVisible("TotalQuantity", false);
            SetVisible("HasOrdersLastMonth", false);

            if (dgvProducts.Columns.Contains("Photo"))
            {
                DataGridViewImageColumn photo = dgvProducts.Columns["Photo"] as DataGridViewImageColumn;

                if (photo != null)
                {
                    photo.HeaderText = "Фото";
                    photo.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    photo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    photo.Width = 100;
                    photo.MinimumWidth = 85;
                    photo.DisplayIndex = 0;
                }
            }

            if (dgvProducts.Columns.Contains("PriceWithDiscount"))
                dgvProducts.Columns["PriceWithDiscount"].DefaultCellStyle.Format = "N2";
        }

        private void SetHeader(string name, string header)
        {
            if (dgvProducts.Columns.Contains(name))
                dgvProducts.Columns[name].HeaderText = header;
        }

        private void SetVisible(string name, bool visible)
        {
            if (dgvProducts.Columns.Contains(name))
                dgvProducts.Columns[name].Visible = visible;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void CmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (currentUser != null)
            {
                if (cart.Count > 0)
                {
                    DialogResult result = MessageBox.Show("При выходе корзина будет очищена. Продолжить?", "Выход из системы", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                        return;
                }

                currentUser = null;
                cart.Clear();

                isLoading = true;

                try
                {
                    txtSearch.Clear();
                    cmbCategory.SelectedIndex = 0;
                    cmbSort.SelectedIndex = 0;
                }
                finally
                {
                    isLoading = false;
                }

                ApplyRole();
                UpdateCartButton();
                LoadProducts();

                return;
            }

            using (Form4 form = new Form4())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    currentUser = form.LoggedInUser;
                    ApplyRole();
                    LoadProducts();
                }
            }
        }

        private void DgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvProducts.Columns.Contains("TotalQuantity"))
                return;

            object value = dgvProducts.Rows[e.RowIndex].Cells["TotalQuantity"].Value;

            if (value == null || value == DBNull.Value)
                return;

            int quantity = Convert.ToInt32(value);

            dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                quantity <= 3 ? Color.FromArgb(255, 128, 128) : Color.White;
        }

        private void DgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int productId;

            if (!int.TryParse(Convert.ToString(dgvProducts.Rows[e.RowIndex].Cells["Id"].Value), out productId))
                return;

            OpenCard(productId);
        }

        private void OpenCard(int productId)
        {
            using (Form2 form = new Form2(productId, currentUser != null, AddToCart))
                form.ShowDialog(this);

            LoadProducts();
        }

        private void BtnCart_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                MessageBox.Show("Для оформления заказа необходимо войти в систему.");
                return;
            }

            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста.");
                return;
            }

            DialogResult result;

            using (Form3 form = new Form3(cart, currentUser.Id))
                result = form.ShowDialog(this);

            UpdateCartButton();
            LoadProducts();

            if (isOrderCreationMode && result == DialogResult.OK)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void BtnOrders_Click(object sender, EventArgs e)
        {
            if (currentUser == null || (currentUser.Role != "Менеджер" && currentUser.Role != "Администратор"))
            {
                MessageBox.Show("Список заказов доступен только менеджерам и администраторам.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Form5 form = new Form5(currentUser))
                form.ShowDialog(this);

            LoadProducts();
        }

        private void AddToCart(CartItem newItem)
        {
            CartItem existing = cart.Find(item => item.ProductItemId == newItem.ProductItemId);

            if (existing != null)
            {
                if (existing.Quantity + newItem.Quantity > existing.Stock)
                {
                    MessageBox.Show("Недостаточно товара на складе.");
                    return;
                }

                existing.Quantity += newItem.Quantity;
            }
            else
            {
                cart.Add(newItem);
            }

            UpdateCartButton();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            foreach (Image image in productImages)
                image.Dispose();
        }
    }
}
