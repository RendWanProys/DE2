using DE.Models;

namespace DE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormClosed += Form1_FormClosed;
        }

        private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (ProductForm.instance != null && !ProductForm.instance.IsDisposed && !ProductForm.instance.Visible)
            {
                ProductForm.instance.Show();
            }
        }
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин!");
                return;
            }

            try
            {
                using (User4smContext db = new User4smContext())
                {
                    UserTable? user = db.UserTables.FirstOrDefault(p => p.Login == login);
                    if (user != null)
                    {
                        ProductForm.Login = user;
                        if (ProductForm.instance == null || ProductForm.instance.IsDisposed)
                        {
                            ProductForm productForm = new ProductForm();
                            productForm.FormClosed += (_, _) => this.Close();
                            productForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            ProductForm.instance.Show();
                            this.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Пользователя с таким логином не существует!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных: " + ex.Message);
            }
        }
    }
}
