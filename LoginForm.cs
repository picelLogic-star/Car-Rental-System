using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalDB_project
{
    // Ensure ": Form" is here so the Designer works
    public partial class LoginForm : Form
    {
        private string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            lblMessage.Text = "";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string query = "SELECT Role FROM Users WHERE Username=@u AND Password=@p";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                    object role = cmd.ExecuteScalar();
                    if (role != null)
                    {
                        this.Hide();
                        if (role.ToString() == "Admin")
                        {
                            new AdminDashboard().ShowDialog();
                        }
                        else
                        {
                            new CustomerDashboard(1).ShowDialog();
                        }
                        this.Close();
                    }
                    else { lblMessage.Text = "Invalid login."; }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}