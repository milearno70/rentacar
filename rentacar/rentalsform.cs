using System;
using System.Collections.Generic;
using System.Windows.Forms;
using rentacar.data;

namespace rentacar
{
    public partial class rentalsform : Form
    {
        carrepository carrepo = new carrepository();
        customerrepository customerrepo = new customerrepository();
        rentalrepository rentalrepo = new rentalrepository();
        List<customer> customers = new List<customer>();
        decimal total = 0;

        public rentalsform()
        {
            InitializeComponent();
        }

        private void rentalsform_load(object sender, EventArgs e)
        {
            dtpstart.Value = DateTime.Today;
            dtpend.Value = DateTime.Today.AddDays(1);
            loadcombos();
            loadrentals();
        }

        void loadcombos()
        {
            cmbcar.DisplayMember = "fullname";
            cmbcar.DataSource = carrepo.getavailable();

            customers = customerrepo.getall();
            cmbcustomer.DisplayMember = "fullname";
            cmbcustomer.ValueMember = "id";
            cmbcustomer.DataSource = customers;

            calcprice();
        }

        void loadrentals()
        {
            List<rental> list;
            if (chkactive.Checked)
                list = rentalrepo.getactive();
            else
                list = rentalrepo.getall();

            dgvrentals.DataSource = list;
            dgvrentals.Columns["id"].Visible = false;
            dgvrentals.Columns["carid"].Visible = false;
            dgvrentals.Columns["customerid"].Visible = false;
            dgvrentals.Columns["carname"].HeaderText = "Masın";
            dgvrentals.Columns["customername"].HeaderText = "Musteri";
            dgvrentals.Columns["startdate"].HeaderText = "Goturme";
            dgvrentals.Columns["enddate"].HeaderText = "Qaytarma";
            dgvrentals.Columns["totalprice"].HeaderText = "Mebleg";
            dgvrentals.Columns["isreturned"].HeaderText = "Qaytarilib";
            dgvrentals.Columns["startdate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dgvrentals.Columns["enddate"].DefaultCellStyle.Format = "dd.MM.yyyy";
        }

        void calcprice()
        {
            total = 0;
            car selectedcar = cmbcar.SelectedItem as car;
            int days = (dtpend.Value.Date - dtpstart.Value.Date).Days;
            if (days < 0)
                days = 0;
            if (selectedcar != null && days > 0)
                total = selectedcar.gettotal(days);
            lbltotal.Text = "Cəmi: " + total + " AZN (" + days + " gün)";
        }

        private void cmbcar_selectedindexchanged(object sender, EventArgs e)
        {
            calcprice();
        }

        private void dtpstart_valuechanged(object sender, EventArgs e)
        {
            calcprice();
        }

        private void dtpend_valuechanged(object sender, EventArgs e)
        {
            calcprice();
        }

        private void btnrent_click(object sender, EventArgs e)
        {
            car selectedcar = cmbcar.SelectedItem as car;
            if (selectedcar == null)
            {
                MessageBox.Show("Boş maşın yoxdur!");
                return;
            }
            if (cmbcustomer.SelectedValue == null)
            {
                MessageBox.Show("Müştəri seçin! Əvvəlcə müştəri əlavə edin.");
                return;
            }
            if (total == 0)
            {
                MessageBox.Show("Qaytarma tarixi götürmə tarixindən sonra olmalıdır!");
                return;
            }

            rental r = new rental();
            r.carid = selectedcar.id;
            r.customerid = (int)cmbcustomer.SelectedValue;
            r.startdate = dtpstart.Value.Date;
            r.enddate = dtpend.Value.Date;
            r.totalprice = total;

            try
            {
                rentalrepo.add(r);
                customer cus = listhelper.findbyid(customers, r.customerid);
                MessageBox.Show("İcarə qeydə alındı: " + cus.fullname);
                loadcombos();
                loadrentals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnreturn_click(object sender, EventArgs e)
        {
            if (dgvrentals.CurrentRow == null)
            {
                MessageBox.Show("Cədvəldən icarə seçin!");
                return;
            }
            rental r = (rental)dgvrentals.CurrentRow.DataBoundItem;
            if (r.isreturned)
            {
                MessageBox.Show("Bu maşın artıq qaytarılıb!");
                return;
            }
            rentalrepo.returncar(r);
            loadcombos();
            loadrentals();
        }

        private void chkactive_checkedchanged(object sender, EventArgs e)
        {
            loadrentals();
        }
    }
}
