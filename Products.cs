using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Properties;

namespace WindowsFormsApp1
{
    public partial class Products : UserControl
    {
        public Products()
        {
            InitializeComponent();
        }

        private void pick_Product_Click(object sender, EventArgs e)
        {

        }

        public void Fill(Product product)
        {
            lbl_NameProduct.Text = product.name;
            lbl_manufacturer.Text = product.Manufacturer1.name;
            lbl_supplier.Text = product.Supplier1.name;
            lbl_count.Text = product.quantity.ToString() + " шт.";
            lbl_oldprice.Text = product.price.ToString();
            lbl_price.Text = product.price.ToString();
            lbl_discount.Text= product.discount.ToString();

            if(product.discount == 0)
            {
                lbl_oldprice.Hide();
                lbl_discount.Hide();
            } else
            {
                lbl_oldprice.ForeColor = System.Drawing.Color.Red;
                this.lbl_oldprice.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Strikeout, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
                lbl_price.Text = Math.Round(product.price * (1 - product.discount / 100m), 2).ToString();
            }
            lbl_oldprice.Text += " руб.";
            lbl_price.Text += " руб";
            lbl_discount.Text += " %";

            string fileName = product.photo == null ? "" : product.photo.Trim();
            string photoPath = Path.Combine(Application.StartupPath, "Resources", "Picture", fileName);

            

            if (fileName == "" || !File.Exists(photoPath))
            {
                photoPath = Path.Combine(Application.StartupPath, "Resources", "picture.png");
            }

            pick_Product.SizeMode = PictureBoxSizeMode.Zoom;
            pick_Product.Image = Image.FromFile(photoPath);
            
            
            





        }
    }
}
