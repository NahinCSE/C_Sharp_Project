using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace On_Demand_Bodyguard_and_Self_Defence_Service_Company
{
    public partial class Form3 : Form
    {
        string ConnectionString = "Data Source=DESKTOP-65OG9ER\\SQLEXPRESS;Initial Catalog=BodyguardServiceProttoy;Integrated Security=True;TrustServerCertificate=True";

        public Form3()
        {
            InitializeComponent();

            Dashboard();

            cmbFilterBox.Items.AddRange(new string[]
            {
                "CustomerID",
                "Start Date-Time",
                "Peyment Status"
            });
        }

        private void CustomerData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            Dashboard();
            cmbFilterBox.SelectedIndex = -1;
            txtFilterBox.Clear();
        }

        private void Filter_Click(object sender, EventArgs e)
        {
            if (cmbFilterBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a filter type");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFilterBox.Text))
            {
                MessageBox.Show("Please enter search value");
                return;
            }

            string columnName = "";

            if (cmbFilterBox.Text == "CustomerID")
                columnName = "CustomerID";
          
            else if (cmbFilterBox.Text == "Start Date-Time")
                columnName = "StartDT";
            else if (cmbFilterBox.Text == "Peyment Status")
                columnName = "Payment";

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query =
                    "SELECT CustomerID, FullName, Mobile, Medical, ServiceType,  StartDT, Duration, Payment " +
                    "FROM ProtyayCustomerRegistration " +
                    "WHERE " + columnName + " LIKE @search";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txtFilterBox.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                CustomerData.DataSource = dt;
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
           Form2 f2 = new Form2();
           f2.Show();
            this.Hide();
        }

        private void LoadAllCustomers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = "SELECT CustomerID, FullName, Mobile, Medical, ServiceType, ServiceStatus, StartDT, Duration, Payment FROM ProtyayCustomerRegistration";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    CustomerData.DataSource = dt;

                    CustomerData.Columns["CustomerID"].HeaderText = "Customer ID";
                    CustomerData.Columns["FullName"].HeaderText = "Full Name";
                    CustomerData.Columns["Medical"].HeaderText = "Medical Condiotion";
                    CustomerData.Columns["Mobile"].HeaderText = "Mobile Number";
                    CustomerData.Columns["ServiceType"].HeaderText = "Service Type";
                    CustomerData.Columns["Duration"].HeaderText = "Duration";
                    //CustomerData.Columns["ServiceStatus"].HeaderText = "Service Status";
                    CustomerData.Columns["StartDT"].HeaderText = "Start Date-Time";
                    CustomerData.Columns["Payment"].HeaderText = "Payment Status";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data:\n" + ex.Message);
            }

        }
        private void Dashboard()
        {
            LoadAllCustomers();
            ActiveCustomers();
            TotalCustomers();
            TotalAmount();
            PendingAmount();
        }

        private void ActiveCustomers()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM ProtyayCustomerRegistration WHERE Payment = 'Paid'";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                txtTACustomer.Text = cmd.ExecuteScalar().ToString();
            }
        }
        private void TotalCustomers()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM ProtyayCustomerRegistration";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                txtTCustomer.Text = cmd.ExecuteScalar().ToString();
            }
        }
        private void PendingAmount()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query = "SELECT SUM(TotalAmount) FROM ProtyayCustomerRegistration WHERE Payment = 'Pending'";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                object result = cmd.ExecuteScalar();

                txtPCustomer.Text = result != DBNull.Value ? Convert.ToDecimal(result).ToString("N2") : "0.00";
            }
        }
        private void TotalAmount()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query = "SELECT SUM(TotalAmount) FROM ProtyayCustomerRegistration";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                object result = cmd.ExecuteScalar();

                txtTAmount.Text = result != DBNull.Value ? Convert.ToDecimal(result).ToString("N2") : "0.00";
            }
        }
    }
    }
