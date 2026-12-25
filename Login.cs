using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Helper;

namespace WindowsFormsApp1
{
    public partial class Login : Form
    {
        private MessageHelper _mh = new MessageHelper();
        private DemoBaseEntities _db = new DemoBaseEntities();
        public Login()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string login = txtBox_login.Text;
            string password = txtBox_password.Text;
            var user =_db.User.Where(u => u.login == login && u.password == password).FirstOrDefault();
            if (user == null)
            {
                _mh.ShowError("Неверный логин или пароль");
                return;
            }
            else
            {
                Session.CurrentUser = user;
                new catalog().Show();
                Close();
            }
        }

        private void btn_user_Click(object sender, EventArgs e)
        {
            new catalog().Show();
            Session.CurrentUser = null;
            Close();
        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Count == 0)
            {
                Application.Exit();
            }
            
        }
    }
}
