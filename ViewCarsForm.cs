using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalDB_project
{
    public partial class ViewCarsForm : Form
    {
        private string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True";
        private int customerId;

        public ViewCarsForm(int custId)
        {
            InitializeComponent();
            this.customerId = custId;

            // FORCE the load event here manually
            this.Load += new EventHandler(ViewCarsForm_Load);
        }

       
        private void ViewCarsForm_Load(object sender, EventArgs e)
        {
            LoadAvailableCars();
        }
        private void btnRentCar_Click(object sender, EventArgs e)
        {
            // Your logic for renting a car goes here
            MessageBox.Show("Rent button clicked!");
        }
        private void LoadAvailableCars()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string query = "SELECT * FROM Cars WHERE Status = 'Available'";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCars.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cars: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAvailableCars();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            CustomerDashboard dashboard = new CustomerDashboard(customerId);
            dashboard.Show();
            this.Close();
        }
    }
}