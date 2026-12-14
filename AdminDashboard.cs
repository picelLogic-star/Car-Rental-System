using System;
using System.Windows.Forms;

namespace CarRentalDB_project
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void btnManageCars_Click(object sender, EventArgs e)
        {
            ManageCarsForm manageCars = new ManageCarsForm();
            manageCars.ShowDialog();
        }

        private void btnManageCustomers_Click(object sender, EventArgs e)
        {                                                                       

            ManageCustomersForm manageCustomers = new ManageCustomersForm();
            manageCustomers.ShowDialog();
        }

        private void btnManageRentals_Click(object sender, EventArgs e)
        {
            RentalForm rentalForm = new RentalForm();
            rentalForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close(); // close dashboard
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}