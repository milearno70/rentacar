using System;
using System.Windows.Forms;

namespace rentacar
{
    public partial class loginform : Form
    {
        public loginform()
        {
            InitializeComponent();
        }

        private void btnlogin_click(object sender, EventArgs e)
        {
            if (txtuser.Text == "lalinody" && txtpass.Text == "4679")
            {
                mainform main = new mainform();
                this.Hide();
                main.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("istifadeci adi və ya parol yanlisdir");
                txtpass.Clear();
                txtpass.Focus();
            }
        }
    }
}
