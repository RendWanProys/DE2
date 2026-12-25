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
    public partial class CartControl : UserControl
    {
        private Order _order;
        private ShoppingСartForm shoppingСartForm;
        public CartControl(Order order, ShoppingСartForm shoppingСart)
        {
            InitializeComponent();
            _order = order;
            shoppingСartForm = shoppingСart;
            label1.Text = order.Article;
            label2.Text = order.Quantity.ToString();
            label3.Text = "Дата заказа: " + order.Dateorder.ToString();
            label4.Text = "Дата доставки: " + order.Datedelivery.ToString();
            using (User4smContext db = new User4smContext())
            {

                string? image = db.Tovars.FirstOrDefault(p => p.Article == order.Article)!.Photo;
                if (image != "")
                    pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + image);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ProductForm.order.Remove(_order);
            shoppingСartForm.UpdateForm();
            ProductForm.instance.UpdateCart();
        }
    }
}

