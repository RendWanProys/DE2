using DE.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DE
{
    public partial class FormOrder : Form
    {
        private Tovar _tovar;
        public FormOrder(Tovar tovar)
        {
            InitializeComponent();
            _tovar = tovar;
            label1.Text = tovar.Category + " | " + tovar.TovarrName;
            label2.Text = "Производитель: " + tovar.Manufacturer;
            label4.Text = "Поставщик: " + tovar.Manufacturer;
            label3.Text = tovar.Descriptoin;
            label5.Text = tovar.Price.ToString();
            label7.Text = tovar.Quanity.ToString() + " " + tovar.Unit;
            if (tovar.Photo != "")
                pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + tovar.Photo);
            using (User4smContext db = new User4smContext())
            {
                comboBox1.DataSource = db.PointTables.ToList();
                comboBox1.DisplayMember = nameof(PointTable.Orderpoint);
                comboBox1.ValueMember = nameof(PointTable.Addres);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Order order = new Order();
            order.Dateorder = DateOnly.FromDateTime(DateTime.Now);
            order.Datedelivery = DateOnly.FromDateTime(dateTimePicker1.Value.Date);
            order.Login = ProductForm.Login.Login;
            order.Quantity = int.Parse(textBox1.Text);
            order.Orderpoint = (int)comboBox1.SelectedValue;
            order.Article = _tovar.Article;
            using (User4smContext db = new User4smContext())
            {
                List<Order> orders = db.Orders.ToList();
                int max = 0;
                foreach (var item in orders)
                {
                    if (item.Code > max) max = item.Code;
                }
                order.Code = max + 1;
            }
            using (User4smContext db = new User4smContext())
            {
                List<Order> orders = db.Orders.ToList();
                int max = 0;
                foreach (var item in orders)
                {
                    if (item.Quantity > max) max = item.Quantity;
                }
                order.Quantity = max + 1;
            }
            order.Status = "Новый";
            ProductForm.order.Add(order);
            ProductForm.instance.UpdateCart();
            this.Close();
        }
    }
}
