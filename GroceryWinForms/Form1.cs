using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GroceryWinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var db = new GroceryDbEntities())
            {
                // Find user by username
                var user = db.UsersTs
                    .FirstOrDefault(u => u.UserName == txtUsername.Text);

                if (user == null)
                {
                    MessageBox.Show("No users found!");
                }
                else if (user.Password != txtPassword.Text)
                {
                    MessageBox.Show("Incorrect Password");
                }
                else
                {
                    Form2 f2 = new Form2();
                    f2.Show();
                    this.Hide();
                }
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}