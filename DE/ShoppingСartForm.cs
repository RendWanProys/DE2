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
    public partial class ShoppingСartForm : Form
    {
        public ShoppingСartForm()
        {
            InitializeComponent();
            UpdateForm();
        }

        public void UpdateForm()
        {
            panel1.Controls.Clear();
            int y = 0;
            foreach (Order order in ProductForm.order)
            {
                CartControl pc = new CartControl(order, this);
                pc.Top = y;
                panel1.Controls.Add(pc);
                y += pc.Height;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (User4smContext db = new User4smContext())
            {
                db.Orders.AddRange(ProductForm.order);
                db.SaveChanges();
                ProductForm.order.Clear();
                MessageBox.Show("Заказ успешно создан!");
                this.Close();
            }
        }
    }
}
