using System;
using System.Windows.Forms;

namespace PetOrders
{
    public partial class Form4 : Form
    {
        public UserInfo LoggedInUser { get; private set; }

        public Form4()
        {
            InitializeComponent();

            btnEnter.Click += BtnEnter_Click;
            btnCancel.Click += (s, e) => Close();

            AcceptButton = btnEnter;
            CancelButton = btnCancel;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
        }

        private void BtnEnter_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();

            if (login == "")
            {
                MessageBox.Show("Введите логин.");
                return;
            }

            UserInfo user = Db.GetUserByLogin(login);

            if (user == null)
            {
                MessageBox.Show("Пользователь не найден.");
                return;
            }

            LoggedInUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}