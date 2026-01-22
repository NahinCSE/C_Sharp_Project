using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace On_Demand_Bodyguard_and_Self_Defence_Service_Company
{
    public partial class Form8 : Form
    {
        // Connection string for your local SQL Express instance
        private readonly string ConnectionString =
            "Data Source=DESKTOP-65OG9ER\\SQLEXPRESS;Initial Catalog=BodyguardServiceProttoy;Integrated Security=True;TrustServerCertificate=True";

        public Form8()
        {
            InitializeComponent();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            // 1. Capture Form Values
            string name = Nameguna2TextBox2.Text.Trim();
            string phone = Phoneguna2TextBox2.Text.Trim();
            string email = Emailguna2TextBox2.Text.Trim();
            string address = Addressguna2TextBox2.Text.Trim();
            DateTime dob = DateofBirthguna2DateTimePicker1.Value;
            DateTime joinDate = JoinDateguna2DateTimePicker1.Value;

            // 2. Determine Gender Selection
            string gender = string.Empty;
            if (radioButton1.Checked) gender = radioButton1.Text;
            else if (radioButton2.Checked) gender = radioButton2.Text;
            else if (radioButton3.Checked) gender = radioButton3.Text;

            // 3. Robust Validation
            if (!ValidateInputs(name, phone, address, gender)) return;

            // 4. Database Operation
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    // Parameterized query to prevent SQL injection
                    string sql = @"INSERT INTO Employee 
                                 (Name, DateOfBirth, Phone, Email, Address, JoinDate, Gender) 
                                 VALUES 
                                 (@Name, @DateOfBirth, @Phone, @Email, @Address, @JoinDate, @Gender)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        // Adding parameters with explicit null handling for optional fields
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@DateOfBirth", dob);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? DBNull.Value : (object)email);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.AddWithValue("@JoinDate", joinDate);
                        cmd.Parameters.AddWithValue("@Gender", gender);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Employee information saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Navigate back to Dashboard/Form3
                Form9 f9 = new Form9();
                f9.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper Method for Validation
        private bool ValidateInputs(string name, string phone, string address, string gender)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Phone number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}