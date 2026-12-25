using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class catalog : Form
    {
        private DemoBaseEntities _db = new DemoBaseEntities();

        public catalog()
        {
            InitializeComponent();
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            new Login().Show();
            Close();
        }

        private void Catalog_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Count == 0)
            {
                Application.Exit();
            }
        }

        private void txtBox_search_TextChanged(object sender, EventArgs e)
        {
            show_product();
        }

        private void btn_orders_Click(object sender, EventArgs e)
        {

        }

        private void btn_cart_Click(object sender, EventArgs e)
        {

        }

        private void catalog_Load(object sender, EventArgs e)
        {

            txtBox_search.Text = string.Empty;
            cb_sort.Items.Add("Без сортировки");
            cb_sort.Items.Add("Цена по убыванию");
            cb_sort.Items.Add("Цена по возрастанию");
            cb_sort.SelectedIndex = 0;
            cmb_cat.Items.Add("Все категории");
            cmb_cat.SelectedIndex = 0;
            foreach (var category in _db.Category.ToList())
            {
                cmb_cat.Items.Add(category.name);
            }

            show_product();

            if (Session.CurrentUser == null)
            {
                lbl_fio.Text = "Гость";
                var hiddenForGuest = new List<Control>
                {
                label1, label2, label3, txtBox_search, cmb_cat,cb_sort, btn_cart,btn_orders
                };
                foreach (var control in hiddenForGuest)
                    control.Hide();
            }
            lbl_fio.Text = $"{Session.CurrentUser.name} {Session.CurrentUser.surname} {Session.CurrentUser.patronymic}".Trim();


        }
        private void show_product()
        {
            var products = _db.Product.ToList();

            string txtSearch = txtBox_search.Text.Trim().ToLower();
            if (txtSearch != "")
            {
                products = products.Where(
                    p => p.name.ToLower().Contains(txtSearch) ||
                    p.description.ToLower().Contains(txtSearch) && p.description != null
                    ).ToList();
            }

            if (cmb_cat.SelectedIndex > 0)
            {
                products = products.Where(p => p.Category1.name == cmb_cat.SelectedItem.ToString()).ToList();
            }

            if (cb_sort.SelectedIndex == 1)
            {
                products = products.OrderBy(p => p.price).ToList();
            }
            else if (cb_sort.SelectedIndex == 2)
            {
                products = products.OrderByDescending(p => p.price).ToList();
            }

            flowLayoutPanel1.Controls.Clear();

            foreach (var product in products)
            {
                var card = new Products();
                card.Fill(product);
                flowLayoutPanel1.Controls.Add(card);
            }
        }
    }
}
