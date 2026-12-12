using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using rentacar.data;

namespace rentacar
{
    public partial class carsform : Form
    {
        carrepository repo = new carrepository();
        int selectedid = 0;

        public carsform()
        {
            InitializeComponent();
        }

        private void carsform_load(object sender, EventArgs e)
        {
            loadcars();
        }

        void showcars(List<car> list)
        {
            dgvcars.DataSource = list;
            dgvcars.Columns["id"].Visible = false;
            dgvcars.Columns["fullname"].Visible = false;
            dgvcars.Columns["brand"].HeaderText = "Marka";
            dgvcars.Columns["model"].HeaderText = "Model";
            dgvcars.Columns["caryear"].HeaderText = "İl";
            dgvcars.Columns["plate"].HeaderText = "Nomrə";
            dgvcars.Columns["dailyprice"].HeaderText = "Gundelik qiymet";
            dgvcars.Columns["isavailable"].HeaderText = "Bosdur";
        }

        void loadcars()
        {
            showcars(repo.getall());
        }

        void clearfields()
        {
            selectedid = 0;
            txtbrand.Clear();
            txtmodel.Clear();
            txtyear.Clear();
            txtplate.Clear();
            txtprice.Clear();
            txtbrand.Focus();
        }

        bool checkfields()
        {
            if (txtbrand.Text.Trim() == "" || txtmodel.Text.Trim() == "" || txtplate.Text.Trim() == "")
            {
                MessageBox.Show("Marka model nomre bos olabillmez");
                return false;
            }
            int year;
            if (!int.TryParse(txtyear.Text, out year) || year < 1990 || year > DateTime.Now.Year + 1)
            {
                MessageBox.Show("il duzgun teyin edilmeyib");
                return false;
            }
            decimal price;
            if (!decimal.TryParse(txtprice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Qiymet duzgun deyin edilmeyib");
                return false;
            }
            return true;
        }

        car readfields()
        {
            car c = new car();
            c.id = selectedid;
            c.brand = txtbrand.Text.Trim();
            c.model = txtmodel.Text.Trim();
            c.caryear = int.Parse(txtyear.Text);
            c.plate = txtplate.Text.Trim();
            c.dailyprice = decimal.Parse(txtprice.Text);
            return c;
        }

        private void btnadd_click(object sender, EventArgs e)
        {
            if (!checkfields())
                return;
            if (repo.plateexists(txtplate.Text.Trim(), 0))
            {
                MessageBox.Show("bu nomre var");
                return;
            }
            try
            {
                repo.add(readfields());
                loadcars();
                clearfields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnupdate_click(object sender, EventArgs e)
        {
            if (selectedid == 0)
            {
                MessageBox.Show("evvelce cedveldlen masin secin");
                return;
            }
            if (!checkfields())
                return;
            if (repo.plateexists(txtplate.Text.Trim(), selectedid))
            {
                MessageBox.Show("Bu nomre ile maisn var");
                return;
            }
            try
            {
                repo.update(readfields());
                loadcars();
                clearfields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btndelete_click(object sender, EventArgs e)
        {
            if (selectedid == 0)
            {
                MessageBox.Show("evvelce cedveldlen masin secin");
                return;
            }
            if (repo.hasrentals(selectedid))
            {
                MessageBox.Show("bu masinin icare tarixe si var, silmek olmaz");
                return;
            }
            if (MessageBox.Show("masin silinsin?", "tesdiq", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                repo.delete(selectedid);
                loadcars();
                clearfields();
            }
        }

        private void btnclear_click(object sender, EventArgs e)
        {
            clearfields();
        }

        private void dgvcars_cellclick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            car c = (car)dgvcars.Rows[e.RowIndex].DataBoundItem;
            selectedid = c.id;
            txtbrand.Text = c.brand;
            txtmodel.Text = c.model;
            txtyear.Text = c.caryear.ToString();
            txtplate.Text = c.plate;
            txtprice.Text = c.dailyprice.ToString();
        }

        private void txtsearch_textchanged(object sender, EventArgs e)
        {
            string s = txtsearch.Text.Trim().ToLower();
            showcars(repo.getall().Where(c => c.brand.ToLower().Contains(s) || c.model.ToLower().Contains(s)).ToList());
        }
    }
}
