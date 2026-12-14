using System;
using System.Windows.Forms;

namespace CarRentalDB_project
{
    public partial class CustomerDashboard : Form
    {
        private int customerId;

        public CustomerDashboard(int custID)
        {
            InitializeComponent();
            customerId = custID;
        }

        private void CustomerDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, Customer!";
        }

        private void btnViewCars_Click(object sender, EventArgs e)
        {
            try
            {
                ViewCarsForm vc = new ViewCarsForm(this.customerId);
                vc.StartPosition = FormStartPosition.CenterScreen; // Make sure it's not opening off-screen
                vc.Show();
                // Comment out this.Hide(); for a second to see if the form actually pops up
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open ViewCars: " + ex.Message);
            }
        }

        private void btnMyRentals_Click(object sender, EventArgs e)
        {
            // Add this to see if the ID is even being passed
            MessageBox.Show("Opening Rentals for Customer ID: " + customerId);

            MyRentalsForm myRentals = new MyRentalsForm(customerId);
            myRentals.Show();
            this.Hide();

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close(); // close dashboard
        }
    }
}