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
    public partial class ProductControl : UserControl
    {
        private Tovar tovar;
        private ProductForm productForm;

        public ProductControl(Tovar _tovar, ProductForm _productForm)
        {
            InitializeComponent();
            this.productForm = _productForm;
            tovar = _tovar;
            try
            {
                label1.Text = tovar.Category + " | " + tovar.TovarrName;
                label3.Text = tovar.Descriptoin;
                label4.Text = "Производитель: " + tovar.Manufacturer;
                label5.Text = "Поставщик: " + tovar.Manufacturer;
                label6.Text = "Цена: " + tovar.Price.ToString();
                if (tovar.Quanity == 0)
                {
                    this.BackColor = Color.LightBlue;
                }

                if (tovar.Price > 12)
                {
                    this.BackColor = Color.FromArgb(255, 0xf4, 0xa4, 0x60);
                }

                if (tovar.Price != 0)
                {
                    label6.ForeColor = Color.Red;
                    label6.Font = new Font(label6.Font, FontStyle.Strikeout);
                    var price = tovar.Price * (1f - tovar.Price / 100f);
                    label8.Text = price.ToString("F2");
                }
                else
                {
                    label8.Visible = false;
                }
                label7.Text = tovar.Quanity.ToString() + " " + tovar.Unit;
                label9.Text = tovar.Price.ToString() + "%";
                if (tovar.Photo != "")
                    pictureBox1.Image = Image.FromFile(Environment.CurrentDirectory + @"\Images\" + tovar.Photo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ProductControl_DoubleClick(object sender, EventArgs e)
        {
            if (ProductForm.Login != null)
            {
                FormOrder formOrder = new FormOrder(tovar);
                formOrder.ShowDialog();
            }
        }
    }
}