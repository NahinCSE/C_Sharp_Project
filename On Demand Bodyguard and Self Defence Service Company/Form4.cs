using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace On_Demand_Bodyguard_and_Self_Defence_Service_Company
{
    public partial class Form4 : Form
    {
        string ConnectionString = "Data Source=DESKTOP-65OG9ER\\SQLEXPRESS;Initial Catalog=BodyguardServiceProttoy;Integrated Security=True;TrustServerCertificate=True";
        private int _currentCustomerID;

        public Form4(int CustomerID)
        {
            InitializeComponent();
            this._currentCustomerID = CustomerID;
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                // Updated table name to ProtyayCustomerRegistor to match Form5 logic
                string query = "SELECT ServiceType, Duration, StartDT, Guards, TotalAmount, Payment FROM ProtyayCustomerRegistration WHERE CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", _currentCustomerID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblServiceName.Text = reader["ServiceType"].ToString();
                        lblDuration.Text = reader["Duration"].ToString();
                        lblStartDate.Text = Convert.ToDateTime(reader["StartDT"]).ToShortDateString();

                        // Note: If 'endDT' doesn't exist in your table, you may need to calculate it or remove this line
                        // lblEndDate.Text = CalculateEndDate(); 

                        lblBodyguards.Text = reader["Guards"].ToString();
                        lblTotalPayable.Text = reader["TotalAmount"].ToString();

                        string status = reader["Payment"].ToString();
                        lblPaymentStatus.Text = status;

                        // Disable button if already paid
                        if (status.Equals("Paid", StringComparison.OrdinalIgnoreCase) || status.Equals("Pay Now", StringComparison.OrdinalIgnoreCase))
                        {
                            btnProceedPayment.Enabled = false;
                            btnProceedPayment.Text = "Payment Completed";
                        }
                        else
                        {
                            btnProceedPayment.Enabled = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("No active service records found for this ID.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Retrieval Error: " + ex.Message);
                }
            }
        }

        private void btnProceedPayment_Click(object sender, EventArgs e)
        {
            // Logic to update payment status to 'Paid'
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    string query = "UPDATE ProtyayCustomerRegistration SET Payment = 'Paid' WHERE CustomerID = @CustomerID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerID", _currentCustomerID);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Payment successful!");
                    LoadCustomerData(); // Refresh UI
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form5 f5 = new Form5();
            f5.Show();
            this.Hide();
        }
    }
}