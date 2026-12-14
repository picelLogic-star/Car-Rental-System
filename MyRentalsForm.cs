using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // This fixes the Sql errors

namespace CarRentalDB_project
{
    public partial class MyRentalsForm : Form
    {
        private int customerId;
        private string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True";

        public MyRentalsForm(int custId)
        {
            try
            {
                InitializeComponent();
                this.customerId = custId;
                // Tells the form to load data as soon as it appears
                this.Shown += (s, e) => LoadMyRentals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Crash in Constructor: " + ex.Message);
            }
        }

        private void MyRentalsForm_Load(object sender, EventArgs e)
        {
        }

        private void LoadMyRentals()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string query = "SELECT * FROM Rentals WHERE CustomerId = @cid";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@cid", customerId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvMyRentals.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMyRentals();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            CustomerDashboard dashboard = new CustomerDashboard(customerId);
            dashboard.Show();
            this.Close();
        }
    }
}