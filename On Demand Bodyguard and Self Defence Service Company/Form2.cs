using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace On_Demand_Bodyguard_and_Self_Defence_Service_Company
{
    public partial class Form2 : Form
    {


        string ConnectionString = "Data Source=DESKTOP-65OG9ER\\SQLEXPRESS;Initial Catalog=BodyguardServiceProttoy;Integrated Security=True;TrustServerCertificate=True";

        byte[] photoData = null;

        public Form2()
        {


            InitializeComponent();

            cmbServiceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDuration.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbThreatLevel.DropDownStyle = ComboBoxStyle.DropDownList;



            cmbServiceType.Items.AddRange(new string[]
            {
                 "Bouncer",
                "Personal Bodyguard",
                "Event Security",
                "Female Bodyguard",
                "Self-Defense Training",
                "VIP Protection"
            });



            cmbDuration.Items.AddRange(new string[]
            {
                 "Hour",
                 "Day",
                 "Week"
            });


            cmbThreatLevel.Items.AddRange(new string[]
            {
                  "Low",
                  "Medium",
                  "High"
            });

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Search_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Please enter Customer ID");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = "SELECT * FROM ProtyayCustomerRegistration WHERE CustomerID = @CustomerID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CustomerID", int.Parse(txtCustomerID.Text));

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtCustomerID.Text = reader["CustomerID"].ToString();
                        txtFullName.Text = reader["FullName"].ToString();
                        txtGender.Text = reader["Gender"].ToString();
                       
                        txtNID.Text = reader["NID"].ToString();
                    
                        txtMobile.Text = reader["Mobile"].ToString();
                        //txtAltPhone.Text = reader["AltPhone"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtCurrentAddress.Text = reader["CurAddr"].ToString();
                        txtPermanentAddress.Text = reader["PerAddr"].ToString();
                        //txtEmergencyName.Text = reader["EmName"].ToString();
                        txtEmergencyNumber.Text = reader["EmNum"].ToString();


                        cmbServiceType.Text = reader["ServiceType"].ToString();
                       // txtPurpose.Text = reader["Purpose"].ToString();
                        txtMedical.Text = reader["Medical"].ToString();
                        txtLocation.Text = reader["Location"].ToString();
                        cmbDuration.Text = reader["Duration"].ToString();
                        dtpStart.Value = Convert.ToDateTime(reader["StartDT"]);
                       // dtpEnd.Value = Convert.ToDateTime(reader["endDT"]);
                        cmbThreatLevel.Text = reader["Threat"].ToString();
                       // cmbExperience.Text = reader["Experience"].ToString();
                        txtGuards.Text = reader["Guards"].ToString();
                        txtAmount.Text = reader["TotalAmount"].ToString();
                        txtPeyment.Text = reader["Payment"].ToString();
                        txtNote.Text = reader["Notes"].ToString();
                      //  cmbServiceStatus.Text = reader["ServiceStatus"].ToString();
                        txtDuration.Text = reader["DurationT"].ToString();


                        if (reader["Photo"] != DBNull.Value)
                        {
                            byte[] img = (byte[])reader["Photo"];
                            photoData = img;

                            using (MemoryStream ms = new MemoryStream(img))
                            {
                                pictureBox.Image = Image.FromStream(ms);
                            }

                            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                            pictureBox.Refresh();
                        }
                        else
                        {
                            pictureBox.Image = null;
                        }

                    }
                    else
                    {
                        MessageBox.Show("Customer not found!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error:\n" + ex.Message);
            }
        }
        private void AllCustomer_Click(object sender, EventArgs e)
        {
           // Form7 f7 = new Form7();
           // f7.Show();
            this.Hide();
        }

        private void Delete1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerID.Text, out int customerId))
            {
                MessageBox.Show("Search a customer first!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = "DELETE FROM ProtyayCustomerRegistration WHERE CustomerID=@CustomerID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Customer deleted successfully!");
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error:\n" + ex.Message);
            }
        }
        private void Update1_Click(object sender, EventArgs e)
        {
           
        }
        private void Reset1_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void Back1_Click(object sender, EventArgs e)
        {
          //  Form3 f3 = new Form3();
         //   f3.Show();
            this.Hide();
        }
        private void ClearForm()
        {
            txtFullName.Clear();
            txtNID.Clear();
            //txtPassport.Clear();
            txtMobile.Clear();
           // txtAltPhone.Clear();
            txtEmail.Clear();
            txtCurrentAddress.Clear();
            txtPermanentAddress.Clear();
           // txtEmergencyName.Clear();
            txtEmergencyNumber.Clear();
            txtLocation.Clear();
            txtGuards.Clear();
            txtNote.Clear();
            txtAmount.Clear();
            txtMedical.Clear();
           // txtPurpose.Clear();
            txtGender.Clear();
            txtPeyment.Clear();
            txtDuration.Clear();
            
            cmbServiceType.SelectedIndex = -1;
            cmbDuration.SelectedIndex = -1;
            cmbThreatLevel.SelectedIndex = -1;
           
          //  dtpDOB.Value = DateTime.Today;
            dtpStart.Value = DateTime.Now;
          //  dtpEnd.Value = DateTime.Now;

            pictureBox.Image = null;
            photoData = null;

            txtCustomerID.Clear();

        }

        private void Back1_Click_1(object sender, EventArgs e)
        {
           // Form3 f3 = new Form3();
           // f3.Show();
            this.Hide();
        }

        private void Back1_Click_2(object sender, EventArgs e)
        {
            Form7 f7 = new Form7();
            f7.Show();
            this.Hide();
        }

        private void Reset1_Click_1(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void Update1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Search a customer first!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = "UPDATE ProtyayCustomerRegistration SET FullName = @FullName,Gender=@Gender, NID = @NID,Mobile=@Mobile, Email = @Email,CurAddr = @CurAddr,PerAddr=@PerAddr, EmNum = @EmNum,ServiceType = @ServiceType, Medical = @Medical, Location = @Location, Duration = @Duration,StartDT = @StartDT, Threat = @Threat, Guards = @Guards,TotalAmount=@TotalAmount, Payment=@Payment, Notes=@Notes,Photo=@Photo, DurationT=@DurationT  WHERE CustomerID = @CustomerID ";

                    SqlCommand cmd = new SqlCommand(query, con);

                    if (!int.TryParse(txtGuards.Text, out _) || !decimal.TryParse(txtAmount.Text, out _))
                    {
                        MessageBox.Show("Invalid guards or amount value");
                        return;
                    }

                    cmd.Parameters.AddWithValue("@CustomerID", int.Parse(txtCustomerID.Text));
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@Gender", txtGender.Text);
                    //   cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value);
                    cmd.Parameters.AddWithValue("@NID", txtNID.Text);
                    //  cmd.Parameters.AddWithValue("@Passport", txtPassport.Text);
                    cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text);
                    // cmd.Parameters.AddWithValue("@AltPhone", txtAltPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@CurAddr", txtCurrentAddress.Text);
                    cmd.Parameters.AddWithValue("@PerAddr", txtPermanentAddress.Text);
                    //   cmd.Parameters.AddWithValue("@EmName", txtEmergencyName.Text);
                    cmd.Parameters.AddWithValue("@EmNum", txtEmergencyNumber.Text);
                    cmd.Parameters.AddWithValue("@ServiceType", cmbServiceType.Text);
                    // cmd.Parameters.AddWithValue("@Purpose", txtPurpose.Text);
                    cmd.Parameters.AddWithValue("@Medical", txtMedical.Text);
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text);
                    cmd.Parameters.AddWithValue("@Duration", cmbDuration.Text);
                    cmd.Parameters.AddWithValue("@StartDT", dtpStart.Value);
                   // cmd.Parameters.AddWithValue("@endDT", dtpEnd.Value);
                    cmd.Parameters.AddWithValue("@Threat", cmbThreatLevel.Text);
                    //  cmd.Parameters.AddWithValue("@Experience", cmbExperience.Text);
                    cmd.Parameters.AddWithValue("@Guards", int.Parse(txtGuards.Text));
                    cmd.Parameters.AddWithValue("@TotalAmount", decimal.Parse(txtAmount.Text));
                    cmd.Parameters.AddWithValue("@Payment", txtPeyment.Text);
                    cmd.Parameters.AddWithValue("@Notes", txtNotes.Text);
                    cmd.Parameters.AddWithValue("@Photo", (object)photoData ?? DBNull.Value);
                    // cmd.Parameters.AddWithValue("@ServiceStatus", cmbServiceStatus.Text);
                    cmd.Parameters.AddWithValue("@DurationT", decimal.Parse(txtDuration.Text));


                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer updated successfully!");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed:\n" + ex.Message);
            }
        }

        private void AllCustomer_Click_1(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.Show();
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }
    }
}
