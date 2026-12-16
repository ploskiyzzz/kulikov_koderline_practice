using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace PetOrders
{
    public partial class Form3 : Form
    {
        private List<CartItem> cart;
        private int userId;

        public Form3()
        {
            InitializeComponent();

            cart = new List<CartItem>();

            ConfigureGrid();

            btnIncrease.Click += BtnIncrease_Click;
            btnDecrease.Click += BtnDecrease_Click;
            btnRemove.Click += BtnRemove_Click;
            btnCancel.Click += BtnCancel_Click;
            btnConfirm.Click += BtnConfirm_Click;

            cmbCustomer.SelectedIndexChanged += (s, e) => UpdateConfirmButton();
        }

        public Form3(List<CartItem> items, int userId) : this()
        {
            cart = items ?? new List<CartItem>();
            this.userId = userId;

            LoadCustomers();
            UpdateCart();
        }

        private void ConfigureGrid()
        {
            dgvCart.AutoGenerateColumns = true;
            dgvCart.ReadOnly = true;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.MultiSelect = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.RowHeadersVisible = false;
        }

        private void LoadCustomers()
        {
            try
            {
                cmbCustomer.DisplayMember = "FullName";
                cmbCustomer.ValueMember = "Id";
                cmbCustomer.DataSource = Db.GetCustomers();
                cmbCustomer.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить покупателей: " + ex.Message);
            }
        }

        private void UpdateCart()
        {
            DataTable table = new DataTable();

            table.Columns.Add("ProductItemId", typeof(int));
            table.Columns.Add("ProductName", typeof(string));
            table.Columns.Add("SizeValue", typeof(string));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("Sum", typeof(decimal));

            decimal total = 0;

            foreach (CartItem item in cart)
            {
                decimal sum = item.Price * item.Quantity;

                table.Rows.Add(item.ProductItemId, item.ProductName, item.SizeValue, item.Quantity, item.Price, sum);

                total += sum;
            }

            dgvCart.DataSource = table;

            dgvCart.Columns["ProductItemId"].Visible = false;
            dgvCart.Columns["ProductName"].HeaderText = "Товар";
            dgvCart.Columns["SizeValue"].HeaderText = "Размер";
            dgvCart.Columns["Quantity"].HeaderText = "Количество";
            dgvCart.Columns["Price"].HeaderText = "Цена";
            dgvCart.Columns["Sum"].HeaderText = "Сумма";

            dgvCart.Columns["Price"].DefaultCellStyle.Format = "N2";
            dgvCart.Columns["Sum"].DefaultCellStyle.Format = "N2";

            lblTotal.Text = total.ToString("N2") + " ₽";

            if (dgvCart.Rows.Count > 0)
            {
                dgvCart.Rows[0].Selected = true;
                dgvCart.CurrentCell = dgvCart.Rows[0].Cells["ProductName"];
            }

            btnIncrease.Enabled = cart.Count > 0;
            btnDecrease.Enabled = cart.Count > 0;
            btnRemove.Enabled = cart.Count > 0;

            UpdateConfirmButton();
        }

        private void UpdateConfirmButton()
        {
            btnConfirm.Enabled =
                cart.Count > 0 &&
                cmbCustomer.SelectedIndex >= 0 &&
                userId > 0;
        }

        private CartItem GetSelectedItem()
        {
            if (dgvCart.CurrentRow == null)
                return null;

            int id = Convert.ToInt32(
                dgvCart.CurrentRow.Cells["ProductItemId"].Value);

            return cart.Find(item => item.ProductItemId == id);
        }

        private void ChangeQuantity(int change)
        {
            CartItem item = GetSelectedItem();

            if (item == null)
                return;

            if (item.Quantity + change > item.Stock)
            {
                MessageBox.Show("Недостаточно товара на складе.");
                return;
            }

            if (item.Quantity + change < 1)
            {
                MessageBox.Show("Количество не может быть меньше единицы.");
                return;
            }

            item.Quantity += change;
            UpdateCart();
        }

        private void BtnIncrease_Click(object sender, EventArgs e)
        {
            ChangeQuantity(1);
        }

        private void BtnDecrease_Click(object sender, EventArgs e)
        {
            ChangeQuantity(-1);
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            CartItem item = GetSelectedItem();

            if (item == null)
                return;

            DialogResult result = MessageBox.Show("Удалить выбранную позицию?", "Подтверждение",
            MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                cart.Remove(item);
                UpdateCart();
            }
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedValue == null || userId <= 0 || cart.Count == 0)
            {
                MessageBox.Show("Проверьте данные заказа.");
                return;
            }

            try
            {
                int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);

                int orderId = Db.SaveOrder(customerId, userId, cart);

                cart.Clear();
                UpdateCart();

                MessageBox.Show("Заказ №" + orderId + " успешно оформлен.", "Заказ сохранён",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось оформить заказ: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (cart.Count > 0)
            {
                DialogResult result = MessageBox.Show("Отменить оформление и очистить корзину?",
                "Подтверждение", MessageBoxButtons.YesNo);

                if (result != DialogResult.Yes)
                    return;

                cart.Clear();
            }

            Close();
        }
    }
}