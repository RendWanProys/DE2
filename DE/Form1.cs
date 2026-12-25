using DE.Models;

namespace DE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            using (User4smContext db = new User4smContext())
            {
                UserTable user = db.UserTables.FirstOrDefault(p => p.Login == textBoxLogin.Text)!;
                if (user != null)
                {
                    ProductForm.Login = user;
                    ProductForm.instance.Show();
                    this.Close();

                }
                else MessageBox.Show("Пользователя с таким логином не существует!");
            }
        }
    }
}
