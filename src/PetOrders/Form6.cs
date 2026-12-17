
using System;
using System.Data;
using System.Windows.Forms;

namespace PetOrders
{
    public partial class Form6 : Form
    {
        private readonly int orderId;
        private readonly bool isAdmin;

        public Form6() : this(0, false)
        {
        }

        public Form6(int orderId, bool isAdmin)
        {
            InitializeComponent();

            this.orderId = orderId;
            this.isAdmin = isAdmin;

            Load += Form6_Load;
            btnClose.Click += BtnClose_Click;
            btnSaveDate.Click += BtnSaveDate_Click;
            btnDeleteItem.Click += BtnDeleteItem_Click;
            dgvOrderItems.SelectionChanged += DgvOrderItems_SelectionChanged;

            dtpOrderDate.Enabled = isAdmin;
            btnSaveDate.Visible = isAdmin;
            btnDeleteItem.Visible = isAdmin;

            btnSaveDate.Enabled = isAdmin;
            btnDeleteItem.Enabled = false;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            if (orderId <= 0)
            {
                MessageBox.Show("Не указан номер заказа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            try
            {
                LoadOrderInfo();
                LoadOrderItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказ.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void LoadOrderInfo()
        {
            DataTable order = Db.GetOrderInfo(orderId);

            if (order.Rows.Count == 0)
                throw new Exception("Заказ не найден.");

            DataRow row = order.Rows[0];

            lblOrderNumber.Text = "Заказ №: " + Convert.ToString(row["OrderId"]);
            lblCustomer.Text = "Клиент: " + Convert.ToString(row["CustomerName"]);
            dtpOrderDate.Value = Convert.ToDateTime(row["OrderDate"]);
        }

        private void LoadOrderItems()
        {
            DataTable items = Db.GetOrderItems(orderId);

            dgvOrderItems.AutoGenerateColumns = true;
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.AllowUserToDeleteRows = false;
            dgvOrderItems.MultiSelect = false;
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderItems.RowHeadersVisible = false;
            dgvOrderItems.DataSource = items;

            dgvOrderItems.Columns["ProductName"].HeaderText = "Товар";
            dgvOrderItems.Columns["Manufacturer"].HeaderText = "Производитель";
            dgvOrderItems.Columns["SizeValue"].HeaderText = "Размер";
            dgvOrderItems.Columns["Quantity"].HeaderText = "Количество";
            dgvOrderItems.Columns["UnitPrice"].HeaderText = "Цена за единицу";
            dgvOrderItems.Columns["LineTotal"].HeaderText = "Сумма";

            dgvOrderItems.Columns["OrderItemId"].Visible = false;
            dgvOrderItems.Columns["ProductItemId"].Visible = false;

            dgvOrderItems.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
            dgvOrderItems.Columns["LineTotal"].DefaultCellStyle.Format = "N2";

            decimal total = 0;

            foreach (DataRow row in items.Rows)
                total += Convert.ToDecimal(row["LineTotal"]);

            lblTotal.Text = "Итого: " + total.ToString("N2") + " руб.";

            UpdateDeleteButton();
        }

        private void DgvOrderItems_SelectionChanged(object sender, EventArgs e)
        {
            UpdateDeleteButton();
        }

        private void UpdateDeleteButton()
        {
            btnDeleteItem.Enabled = isAdmin && dgvOrderItems.SelectedRows.Count > 0;
        }

        private void BtnSaveDate_Click(object sender, EventArgs e)
        {
            if (!isAdmin)
                return;

            try
            {
                Db.UpdateOrderDate(orderId, dtpOrderDate.Value);

                MessageBox.Show("Дата заказа успешно изменена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить дату заказа.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteItem_Click(object sender, EventArgs e)
        {
            if (!isAdmin)
                return;

            if (dgvOrderItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товарную позицию.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderItemId;

            if (!int.TryParse(Convert.ToString(dgvOrderItems.SelectedRows[0].Cells["OrderItemId"].Value), out orderItemId))
                return;

            DialogResult result = MessageBox.Show("Удалить выбранную товарную позицию? Остаток товара будет восстановлен.", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                Db.DeleteOrderItem(orderItemId);
                LoadOrderItems();

                MessageBox.Show("Товарная позиция удалена, остаток восстановлен.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить товарную позицию.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}