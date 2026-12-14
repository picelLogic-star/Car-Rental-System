using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalDB_project
{
    public partial class RentalForm : Form
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True";

        public RentalForm()
        {
            InitializeComponent();
        }

        private void RentalForm_Load(object sender, EventArgs e)
        {
            LoadAllData();
        }

        private void LoadAllData()
        {
            LoadCars();
            LoadCustomers();
            LoadRentals();
        }

        // ================= Load Available Cars =================
        private void LoadCars()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"SELECT CarId,
                                 Car_Name + ' (' + Plate_No + ')' AS CarDisplay
                                 FROM Cars WHERE Status='Available'";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbCars.DisplayMember = "CarDisplay";
                cbCars.ValueMember = "CarId";
                cbCars.DataSource = dt;
            }
        }

        // ================= Load Customers =================
        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT CustomerId, Full_Name FROM Customers", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbCustomers.DisplayMember = "Full_Name";
                cbCustomers.ValueMember = "CustomerId";
                cbCustomers.DataSource = dt;
            }
        }

        // ================= Load Rentals =================
        private void LoadRentals()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"SELECT r.RentalId,
                                        c.Car_Name + ' (' + c.Plate_No + ')' AS Car,
                                        c.Price,
                                        cu.Full_Name AS Customer,
                                        r.RentDate,
                                        r.ReturnDate,
                                        r.TotalAmount,
                                        r.Status
                                 FROM Rentals r
                                 INNER JOIN Cars c ON r.CarId = c.CarId
                                 INNER JOIN Customers cu ON r.CustomerId = cu.CustomerId";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRentals.DataSource = dt;
                dgvRentals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                foreach (DataGridViewRow row in dgvRentals.Rows)
                {
                    if (row.Cells["Status"].Value == null) continue;

                    string status = row.Cells["Status"].Value.ToString();
                    if (status == "Pending")
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                    else if (status == "Returned")
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                }

                dgvRentals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
        }

        // ================= Rent Car =================
        private void btnRent_Click(object sender, EventArgs e)
        {
            if (cbCars.SelectedValue == null || cbCustomers.SelectedValue == null)
            {
                MessageBox.Show("Please select a car and customer.");
                return;
            }

            int carId = Convert.ToInt32(cbCars.SelectedValue);
            int customerId = Convert.ToInt32(cbCustomers.SelectedValue);

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                SqlCommand cmdPrice =
                    new SqlCommand("SELECT Price FROM Cars WHERE CarId=@id", con);
                cmdPrice.Parameters.AddWithValue("@id", carId);
                int price = Convert.ToInt32(cmdPrice.ExecuteScalar());

                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Rentals
                      (CarId, CustomerId, RentDate, TotalAmount, Status)
                      VALUES (@c,@cu,GETDATE(),@t,'Pending')", con);

                cmd.Parameters.AddWithValue("@c", carId);
                cmd.Parameters.AddWithValue("@cu", customerId);
                cmd.Parameters.AddWithValue("@t", price);
                cmd.ExecuteNonQuery();

                SqlCommand cmd2 =
                    new SqlCommand("UPDATE Cars SET Status='Rented' WHERE CarId=@id", con);
                cmd2.Parameters.AddWithValue("@id", carId);
                cmd2.ExecuteNonQuery();
            }

            MessageBox.Show("Car rented successfully!");
            LoadAllData();
        }

        // ================= Return Car =================
        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvRentals.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rental.");
                return;
            }

            int rentalId =
                Convert.ToInt32(dgvRentals.SelectedRows[0].Cells["RentalId"].Value);

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                SqlCommand cmdGet =
                    new SqlCommand("SELECT CarId FROM Rentals WHERE RentalId=@r", con);
                cmdGet.Parameters.AddWithValue("@r", rentalId);
                int carId = Convert.ToInt32(cmdGet.ExecuteScalar());

                SqlCommand cmd1 =
                    new SqlCommand(@"UPDATE Rentals
                                     SET ReturnDate=GETDATE(),
                                         Status='Returned'
                                     WHERE RentalId=@r", con);
                cmd1.Parameters.AddWithValue("@r", rentalId);
                cmd1.ExecuteNonQuery();

                SqlCommand cmd2 =
                    new SqlCommand("UPDATE Cars SET Status='Available' WHERE CarId=@id", con);
                cmd2.Parameters.AddWithValue("@id", carId);
                cmd2.ExecuteNonQuery();
            }

            MessageBox.Show("Car returned successfully!");
            LoadAllData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllData();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard dashboard = new AdminDashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}