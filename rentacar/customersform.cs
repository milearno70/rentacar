using System;
using System.Collections.Generic;
using System.Windows.Forms;
using rentacar.data;

namespace rentacar
{
    public partial class customersform : Form
    {
        customerrepository repo = new customerrepository();
        int selectedid = 0;

        public customersform()
        {
            InitializeComponent();
        }

        private void customersform_load(object sender, EventArgs e)
        {
            loadcustomers();
        }

        void loadcustomers()
        {
            dgvcustomers.DataSource = repo.getall();
            dgvcustomers.Columns["id"].Visible = false;
            dgvcustomers.Columns["fullname"].HeaderText = "Ad Soyad";
            dgvcustomers.Columns["phone"].HeaderText = "Telefon";
            dgvcustomers.Columns["licenseno"].HeaderText = "Vesiqe No";
        }

        void clearfields()
        {
            selectedid = 0;
            txtname.Clear();
            txtphone.Clear();
            txtlicense.Clear();
            txtname.Focus();
        }

        bool checkfields()
        {
            if (txtname.Text.Trim() == "" || txtlicense.Text.Trim() == "")
            {
                MessageBox.Show("ad soyad ve vesiqe no bos olabillmez");
                return false;
            }
            return true;
        }

        customer readfields()
        {
            customer c = new customer();
            c.id = selectedid;
            c.fullname = txtname.Text.Trim();
            c.phone = txtphone.Text.Trim();
            c.licenseno = txtlicense.Text.Trim();
            return c;
        }

        private void btnadd_click(object sender, EventArgs e)
        {
            if (!checkfields())
                return;
            repo.add(readfields());
            loadcustomers();
            clearfields();
        }

        private void btnupdate_click(object sender, EventArgs e)
        {
            if (selectedid == 0)
            {
                MessageBox.Show("evvelce cedveldlen musteri secin");
                return;
            }
            if (!checkfields())
                return;
            repo.update(readfields());
            loadcustomers();
            clearfields();
        }

        private void btndelete_click(object sender, EventArgs e)
        {
            if (selectedid == 0)
            {
                MessageBox.Show("evvelce cedveldlen musteri secin");
                return;
            }
            if (repo.hasrentals(selectedid))
            {
                MessageBox.Show("bu musterin icare tarixe si var, silmek olmaz");
                return;
            }
            if (MessageBox.Show("musteri silinsin?", "Tesdiq", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                repo.delete(selectedid);
                loadcustomers();
                clearfields();
            }
        }

        private void btnclear_click(object sender, EventArgs e)
        {
            clearfields();
        }

        private void dgvcustomers_cellclick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            customer c = (customer)dgvcustomers.Rows[e.RowIndex].DataBoundItem;
            selectedid = c.id;
            txtname.Text = c.fullname;
            txtphone.Text = c.phone;
            txtlicense.Text = c.licenseno;
        }
    }
}
