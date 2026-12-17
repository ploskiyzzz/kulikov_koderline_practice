
using System;
using System.Windows.Forms;

namespace PetOrders
{
    public partial class Form5 : Form
    {
        private readonly UserInfo currentUser;
        private readonly bool isAdmin;

        public Form5() : this(null)
        {
        }

        public Form5(UserInfo user)
        {
            InitializeComponent();

            currentUser = user;
            isAdmin = currentUser != null && currentUser.Role == "Администратор";

            Load += Form5_Load;
            btnClose.Click += BtnClose_Click;
            btnView.Click += BtnView_Click;
            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;

            btnView.Enabled = false;
            btnAdd.Enabled = currentUser != null;
            btnDelete.Enabled = false;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                dgvOrders.AutoGenerateColumns = true;
                dgvOrders.DataSource = Db.GetOrders();

                dgvOrders.Columns["OrderId"].HeaderText = "№ заказа";
                dgvOrders.Columns["OrderDate"].HeaderText = "Дата заказа";
                dgvOrders.Columns["CustomerName"].HeaderText = "ФИО клиента";

                dgvOrders.Columns["OrderDate"].DefaultCellStyle.Format = "dd.MM.yyyy";

                dgvOrders.Columns["OrderId"].FillWeight = 20;
                dgvOrders.Columns["OrderDate"].FillWeight = 30;
                dgvOrders.Columns["CustomerName"].FillWeight = 50;

                dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvOrders.MultiSelect = false;

                if (dgvOrders.Rows.Count > 0)
                {
                    dgvOrders.ClearSelection();
                    dgvOrders.Rows[0].Selected = true;
                }

                UpdateButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список заказов.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool selected = dgvOrders.SelectedRows.Count > 0;

            btnView.Enabled = selected;
            btnDelete.Enabled = selected && currentUser != null;
        }

        private void BtnView_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заказ для просмотра.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId;

            if (!int.TryParse(Convert.ToString(dgvOrders.SelectedRows[0].Cells["OrderId"].Value), out orderId))
                return;

            using (Form6 form = new Form6(orderId, isAdmin))
                form.ShowDialog(this);

            LoadOrders();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
                return;

            using (Form1 form = new Form1(currentUser, true))
                form.ShowDialog(this);

            LoadOrders();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentUser == null || dgvOrders.SelectedRows.Count == 0)
                return;

            int orderId;

            if (!int.TryParse(Convert.ToString(dgvOrders.SelectedRows[0].Cells["OrderId"].Value), out orderId))
                return;

            DialogResult result = MessageBox.Show("Удалить выбранный заказ? Все товары из заказа будут возвращены на склад.", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                Db.DeleteOrder(orderId);
                LoadOrders();

                MessageBox.Show("Заказ удалён. Остатки товаров восстановлены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
