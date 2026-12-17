using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PetOrders
{
    public partial class Form2 : Form
    {
        private readonly int productId;
        private readonly bool authorized;
        private readonly Action<CartItem> addToCart;
        private bool isLoadingSizes;

        public Form2(int productId, bool authorized, Action<CartItem> addToCart)
        {
            InitializeComponent();

            this.productId = productId;
            this.authorized = authorized;
            this.addToCart = addToCart;

            cmbSize.SelectedIndexChanged += CmbSize_SelectedIndexChanged;
            btnAddToCart.Click += BtnAddToCart_Click;
            btnClose.Click += (s, e) => Close();

            LoadProduct();
        }

        private void LoadProduct()
        {
            DataTable table = Db.GetProduct(productId);

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Товар не найден.");
                Close();
                return;
            }

            DataRow product = table.Rows[0];

            lblName.Text = product["Name"].ToString();
            lblCategory.Text = "Категория: " + product["Category"];
            lblManufacturer.Text = "Производитель: " + product["Manufacturer"];
            lblComposition.Text = "Состав: " + product["Composition"];
            lblDescription.Text = Convert.ToString(product["Description"]);

            decimal price = Pricing.WithDiscount(Convert.ToDecimal(product["Price"]), Convert.ToInt32(product["HasOrdersLastMonth"]) == 1);

            lblPrice.Text = price.ToString("N2") + " ₽";
            lblStock.Text = "Всего в наличии: " + product["TotalQuantity"];

            LoadProductImage(Convert.ToString(product["ImagePath"]));
            LoadSizes();
        }

        private void LoadProductImage(string path)
        {
            string fullPath = Path.Combine(Application.StartupPath, (path ?? "").Replace('/', Path.DirectorySeparatorChar));

            if (!File.Exists(fullPath))
                fullPath = Path.Combine(Application.StartupPath, "img", "products", "no-image.png");

            if (File.Exists(fullPath))
            {
                using (Image image = Image.FromFile(fullPath))
                    picProduct.Image = new Bitmap(image);
            }
        }

        private void LoadSizes()
        {
            DataTable sizes = Db.GetProductItems(productId);

            sizes.Columns.Add("SizeDisplay", typeof(string));

            foreach (DataRow row in sizes.Rows)
            {
                int stock = Convert.ToInt32(row["Quantity"]);

                row["SizeDisplay"] = stock > 0
                    ? row["SizeValue"] + " (остаток: " + stock + ")"
                    : row["SizeValue"] + " (нет в наличии)";
            }

            isLoadingSizes = true;

            cmbSize.DisplayMember = "SizeDisplay";
            cmbSize.ValueMember = "ProductItemId";
            cmbSize.DataSource = sizes;

            isLoadingSizes = false;

            if (sizes.Rows.Count == 0)
            {
                cmbSize.Enabled = false;
                nudQuantity.Enabled = false;
                btnAddToCart.Enabled = false;
                lblStock.Text = "Нет в наличии";
                return;
            }

            cmbSize.Enabled = true;
            cmbSize.SelectedIndex = 0;
            UpdateStock();
        }

        private void CmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingSizes)
                return;

            DataRowView row = cmbSize.SelectedItem as DataRowView;

            if (row != null && Convert.ToInt32(row["Quantity"]) == 0)
                MessageBox.Show("Выбранный размер отсутствует на складе. Выберите другой размер.", "Нет в наличии", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            UpdateStock();
        }

        private void UpdateStock()
        {
            DataRowView row = cmbSize.SelectedItem as DataRowView;

            if (row == null)
                return;

            int stock = Convert.ToInt32(row["Quantity"]);

            nudQuantity.Minimum = 1;
            nudQuantity.Maximum = Math.Max(1, stock);
            nudQuantity.Value = 1;
            nudQuantity.Enabled = stock > 0;

            lblStock.Text = "Остаток выбранного размера: " + stock;

            btnAddToCart.Enabled = authorized && stock > 0;

            if (!authorized)
                btnAddToCart.Text = "Войдите для покупки";
            else
                btnAddToCart.Text = stock > 0 ? "Добавить в корзину" : "Нет в наличии";
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            DataRowView row = cmbSize.SelectedItem as DataRowView;

            if (row == null || !authorized)
                return;

            int stock = Convert.ToInt32(row["Quantity"]);
            int quantity = Convert.ToInt32(nudQuantity.Value);

            if (stock <= 0 || quantity > stock)
            {
                MessageBox.Show("Недостаточно товара на складе.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CartItem item = new CartItem
            {
                ProductItemId = Convert.ToInt32(row["ProductItemId"]),
                ProductName = lblName.Text,
                SizeValue = Convert.ToString(row["SizeValue"]),
                Quantity = quantity,
                Price = decimal.Parse(lblPrice.Text.Replace(" ₽", "")),
                Stock = stock
            };

            addToCart?.Invoke(item);

            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (picProduct.Image != null)
                picProduct.Image.Dispose();

            base.OnFormClosed(e);
        }
    }
}


