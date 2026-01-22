using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace On_Demand_Bodyguard_and_Self_Defence_Service_Company
{
    public partial class Form5 : Form
    {
        string ConnectionString =
            "Data Source=DESKTOP-65OG9ER\\SQLEXPRESS;Initial Catalog=BodyguardServiceProttoy;Integrated Security=True;TrustServerCertificate=True";

        public Form5()
        {
            InitializeComponent();
        }

        // ================= EMPLOYEE LOGIN =================
        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            string userId = guna2TextBox1.Text.Trim();
            string userPassword = guna2TextBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(userPassword))
            {
                MessageBox.Show("Please enter both ID and Password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT COUNT(*) FROM ss WHERE Id=@ID AND Password=@Password";

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", userId);
                    cmd.Parameters.AddWithValue("@Password", userPassword);

                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Employee Login Successful!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Form2 f2 = new Form2();
                        f2.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Employee ID or Password.",
                            "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error:\n" + ex.Message);
            }
        }

        // ================= CUSTOMER LOGIN =================
        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            string fullName = guna2TextBox1.Text.Trim();
            string customerIDText = guna2TextBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(customerIDText))
            {
                MessageBox.Show("Please enter Full Name and Customer ID.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(customerIDText, out int customerID))
            {
                MessageBox.Show("Customer ID must be a number.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"SELECT COUNT(*) 
                             FROM ProtyayCustomerRegistration 
                             WHERE FullName=@FullName AND CustomerID=@CustomerID";

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);

                    con.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Customer Login Successful!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Form4 f4 = new Form4(customerID);
                        f4.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Customer Name or ID.",
                            "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error:\n" + ex.Message);
            }
        }

        // ================= ADMIN LOGIN =================
        private void Admin_Click(object sender, EventArgs e)
        {
            if (guna2TextBox1.Text == "Protyay" && guna2TextBox2.Text == "123")
            {
                Form9 f9 = new Form9();
                f9.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Admin Credentials.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            Form7 f7 = new Form7();
            f7.Show();
            this.Hide();
        }
    }
}
