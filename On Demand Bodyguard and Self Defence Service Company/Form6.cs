using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; // Required for database operations
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace On_Demand_Bodyguard_and_Self_Defence_Service_Company
{
    public partial class Form6 : Form
    {
        // Connection string provided in your snippet
        string ConnectionString = "Data Source=DESKTOP-65OG9ER\\SQLEXPRESS;Initial Catalog=BodyguardServiceProttoy;Integrated Security=True;TrustServerCertificate=True";

        public Form6()
        {
            InitializeComponent();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            // 1. Validation: Ensure no fields are empty based on the UI
            if (string.IsNullOrWhiteSpace(txtID.Text) || string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtMobile.Text))
            {
                MessageBox.Show("Please fill in all required fields (ID, Name, Mobile, and Password).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Database Insertion Logic
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    // Query based on the fields shown in the Sign Up image
                    string query = @"INSERT INTO ss (ID, Name, Age, Mobile, Address, Country, Password) 
                                   VALUES (@ID, @Name, @Age, @Mobile, @Address, @Country, @Password)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Convert text inputs to appropriate data types
                        cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text.Trim()));
                        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Age", int.TryParse(txtAge.Text, out int age) ? age : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Country", txtCountry.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text); // In a real app, hash this password!

                        con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Navigate back to Login (Form1)
                        Form9 f9 = new Form9();
                        f9.Show();
                        this.Hide();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Handle duplicate ID errors
                if (ex.Number == 2627)
                    MessageBox.Show("This ID is already registered. Please use a different ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            Form9 f9 = new Form9();
            f9.Show();
            this.Hide();
        }
    }
}