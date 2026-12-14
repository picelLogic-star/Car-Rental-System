using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalDB_project
{
    public partial class ManageCarsForm : Form
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True";

        public ManageCarsForm()
        {
            InitializeComponent();
        }

        // ================= Form Load =================
        private void ManageCarsForm_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Available");
            comboBox1.Items.Add("Rented");
            comboBox1.SelectedIndex = 0;

            LoadCars();
        }

        // ================= Load Cars =================
        private void LoadCars()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM Cars", con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dgvCars.DataSource = dt;
                dgvCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        // ================= Clear Fields =================
        private void ClearFields()
        {
            txtBrand.Clear();
            txtPlateNo.Clear();
            txtModel.Clear();
            txtPrice.Clear();
            comboBox1.SelectedIndex = 0;
        }

        // ================= Add Car =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string query = @"INSERT INTO Cars
                                    (Car_Name, Brand, Plate_No, Model, Price, Status)
                                    VALUES (@name,@brand,@plate,@model,@price,@status)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtBrand.Text + " " + txtModel.Text);
                    cmd.Parameters.AddWithValue("@brand", txtBrand.Text);
                    cmd.Parameters.AddWithValue("@plate", txtPlateNo.Text);
                    cmd.Parameters.AddWithValue("@model", txtModel.Text);
                    cmd.Parameters.AddWithValue("@price", Convert.ToInt32(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@status", comboBox1.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Car added successfully!");
                LoadCars();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ================= Update Car =================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a car to update.");
                return;
            }

            if (!ValidateInputs()) return;

            int carID = Convert.ToInt32(dgvCars.SelectedRows[0].Cells["CarID"].Value);

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string query = @"UPDATE Cars SET
                                    Car_Name=@name,
                                    Brand=@brand,
                                    Plate_No=@plate,
                                    Model=@model,
                                    Price=@price,
                                    Status=@status
                                    WHERE CarID=@id";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", txtBrand.Text + " " + txtModel.Text);
                    cmd.Parameters.AddWithValue("@brand", txtBrand.Text);
                    cmd.Parameters.AddWithValue("@plate", txtPlateNo.Text);
                    cmd.Parameters.AddWithValue("@model", txtModel.Text);
                    cmd.Parameters.AddWithValue("@price", Convert.ToInt32(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@status", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@id", carID);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Car updated successfully!");
                LoadCars();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ================= Delete Car =================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a car to delete.");
                return;
            }

            string status = dgvCars.SelectedRows[0].Cells["Status"].Value.ToString();
            if (status == "Rented")
            {
                MessageBox.Show("Cannot delete a rented car.");
                return;
            }

            int carID = Convert.ToInt32(dgvCars.SelectedRows[0].Cells["CarID"].Value);

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Cars WHERE CarID=@id", con);
                    cmd.Parameters.AddWithValue("@id", carID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Car deleted successfully!");
                LoadCars();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ================= Refresh =================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCars();
            ClearFields();
        }

        // ================= Clear Button =================
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // ================= Grid Click =================
        private void dgvCars_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCars.Rows[e.RowIndex];

                txtBrand.Text = row.Cells["Brand"].Value.ToString();
                txtPlateNo.Text = row.Cells["Plate_No"].Value.ToString();
                txtModel.Text = row.Cells["Model"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                comboBox1.Text = row.Cells["Status"].Value.ToString();
            }
        }

        // ================= Back =================
        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard dashboard = new AdminDashboard();
            dashboard.Show();
            this.Hide();
        }

        // ================= Validation =================
        private bool ValidateInputs()
        {
            if (txtBrand.Text == "" || txtPlateNo.Text == "" ||
                txtModel.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return false;
            }

            int price;
            if (!int.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Enter a valid numeric price.");
                return false;
            }

            return true;
        }
    }
}









