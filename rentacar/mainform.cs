using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using rentacar.data;

namespace rentacar
{
    public partial class mainform : Form
    {
        public mainform()
        {
            InitializeComponent();
        }

        private void mainform_load(object sender, EventArgs e)
        {
            loadinfo();
        }

        void loadinfo()
        {
            List<car> cars = new carrepository().getall();
            List<rental> rentals = new rentalrepository().getall();

            int freecars = cars.Count(c => c.isavailable);
            int activerentals = rentals.Count(r => !r.isreturned);
            decimal income = rentals.Sum(r => r.totalprice);

            lblinfo.Text = "umumi masin sayi: " + cars.Count + "\n" +
                           "Bos masin say: " + freecars + "\n" +
                           "Aktiv icare sayi: " + activerentals + "\n" +
                           "umimi gelir:: " + income + " AZN";
        }

        private void btncars_click(object sender, EventArgs e)
        {
            new carsform().ShowDialog();
            loadinfo();
        }

        private void btncustomers_click(object sender, EventArgs e)
        {
            new customersform().ShowDialog();
            loadinfo();
        }

        private void btnrentals_click(object sender, EventArgs e)
        {
            new rentalsform().ShowDialog();
            loadinfo();
        }

        private void btnexit_click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
