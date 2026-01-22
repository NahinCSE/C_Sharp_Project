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
using System.IO;


namespace On_Demand_Bodyguard_and_Self_Defence_Service_Company
{
    public partial class Form1 : Form
    {
        string ConnectionString = "Data Source=DESKTOP-65OG9ER\\SQLEXPRESS;Initial Catalog=BodyguardServiceProttoy;Integrated Security=True;TrustServerCertificate=True";
       
        byte[] photoData = null;
        public Form1()
        {
            InitializeComponent();
            MedicalCondition.Visible = false;
            GenerateCustomerID();
          
           

            cmbServiceType.Items.AddRange(new string[]
           {
                "Bouncer",
                "Personal Bodyguard",
                "Event Security",
                "Female Bodyguard",
                "Self-Defense Training",
                "VIP Protection"
           });

            cmbDuration.Items.AddRange(new string[] { "Hour", "Day", "Week" });
            cmbThreatLevel.Items.AddRange(new string[] { "High", "Medium", "Low" });

            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            cmbPayment.Items.AddRange(new string[] { "Pending", "Pay Now" });

            cmbServiceType.SelectedIndex = 0;
            cmbDuration.SelectedIndex = 0;
            cmbThreatLevel.SelectedIndex = 0;

            cmbGender.SelectedIndex = 0;
            cmbPayment.SelectedIndex = 0;

            cmbServiceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDuration.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbThreatLevel.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPayment.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void GenerateCustomerID()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(MAX(CustomerID),999) + 1 FROM ProtyayCustomerRegistration", con);
                    con.Open();
                    txtCustomerID.Text = cmd.ExecuteScalar().ToString();
                }
            }
            catch
            {
                txtCustomerID.Text = "1000";
            }

            txtCustomerID.ReadOnly = true;
        }

        private void Back_Click(object sender, EventArgs e)
        {
           Form2 f2 = new Form2();
           f2.Show();
           this.Hide();
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            string serviceStatus = "Ongoing";


            int guards = int.Parse(txtGuards.Text);
            decimal totalAmount = decimal.Parse(txtAmount.Text);

            decimal durationT = 0;
            decimal.TryParse(txtDuration.Text, out durationT);



            string medical = "No";
            if (MedicalYes.Checked)
            {
                medical = MedicalCondition.Text.Trim();
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    string query = "INSERT INTO ProtyayCustomerRegistration (CustomerID,FullName,Gender,NID,Mobile,Email,CurAddr,PerAddr,EmNum,ServiceType,Medical,Location,Duration,StartDT,Threat,Guards,TotalAmount,Payment,Notes,Photo,ServiceStatus,DurationT) VALUES (@CustomerID,@FullName,@Gender,@NID,@Mobile,@Email,@CurAddr,@PerAddr,@EmNum,@ServiceType,@Medical,@Location,@Duration,@StartDT,@Threat,@Guards,@TotalAmount,@Payment,@Notes,@Photo,@ServiceStatus,@DurationT)";
                    SqlCommand cmd = new SqlCommand(query, con);


                    cmd.Parameters.AddWithValue("@CustomerID", int.Parse(txtCustomerID.Text));
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                    cmd.Parameters.AddWithValue("@NID", txtNID.Text);
                    cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@CurAddr", txtCurrentAddress.Text);
                    cmd.Parameters.AddWithValue("@PerAddr", txtPermanentAddress.Text);
                    cmd.Parameters.AddWithValue("@EmNum", txtEmergencyNumber.Text);
                    cmd.Parameters.AddWithValue("@ServiceType", cmbServiceType.Text);
                    cmd.Parameters.AddWithValue("@Medical", medical);
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text);
                    cmd.Parameters.AddWithValue("@Duration", cmbDuration.Text);
                    cmd.Parameters.AddWithValue("@StartDT", dtpStart.Value);
                    cmd.Parameters.AddWithValue("@Threat", cmbThreatLevel.Text);
                    cmd.Parameters.AddWithValue("@Guards", guards);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    cmd.Parameters.AddWithValue("@Payment", cmbPayment.Text);
                    cmd.Parameters.AddWithValue("@Notes", txtNotes.Text);
                    cmd.Parameters.AddWithValue("@Photo", (object)photoData ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ServiceStatus", serviceStatus);
                    cmd.Parameters.AddWithValue("@DurationT", durationT);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Registered successfully!");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error:\n" + ex.Message);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtMobile.Text) ||
                string.IsNullOrWhiteSpace(txtGuards.Text) ||
                string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Please fill all required fields!");
                return false;
            }

            if (!int.TryParse(txtGuards.Text, out _))
            {
                MessageBox.Show("Invalid number of guards!");
                return false;
            }

            if (!decimal.TryParse(txtAmount.Text, out _))
            {
                MessageBox.Show("Invalid amount!");
                return false;
            }

            if (MedicalYes.Checked && string.IsNullOrWhiteSpace(MedicalCondition.Text))
            {
                MessageBox.Show("Enter medical condition!");
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtFullName.Clear();
            txtNID.Clear();
            txtMobile.Clear();
            txtEmail.Clear();
            txtCurrentAddress.Clear();
            txtPermanentAddress.Clear();
            txtEmergencyNumber.Clear();
            txtLocation.Clear();
            txtGuards.Clear();
            txtNotes.Clear();
            txtAmount.Clear();
            txtDuration.Clear();
            MedicalCondition.Clear();

            MedicalYes.Checked = MedicalNo.Checked = false;
            MedicalCondition.Visible = false;

            cmbServiceType.SelectedIndex = 0;
            cmbDuration.SelectedIndex = 0;
            cmbThreatLevel.SelectedIndex = 0;
            cmbGender.SelectedIndex = 0;
            cmbPayment.SelectedIndex = 0;


            dtpStart.Value = DateTime.Now;

            pictureBox.Image = null;
            photoData = null;

            GenerateCustomerID();

        }

        private void MedicalYes_CheckedChanged(object sender, EventArgs e)
        {
            if (MedicalYes.Checked)
            {
                MedicalCondition.Visible = true;
            }
        }

        private void MedicalNo_CheckedChanged(object sender, EventArgs e)
        {
            if (MedicalNo.Checked)
            {
                MedicalCondition.Visible = false;
                MedicalCondition.Clear();
            }
        }

        private void Reset_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void PhotoButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox.Image = Image.FromFile(ofd.FileName);
                photoData = File.ReadAllBytes(ofd.FileName);
            }
        }

        private void PhotoButton_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox.Image = Image.FromFile(ofd.FileName);
                photoData = File.ReadAllBytes(ofd.FileName);
            }
        }

        private void Service_Click_1(object sender, EventArgs e)
        {
        }

        private void Basic_Click_1(object sender, EventArgs e)
        {
        }

        private void panelService1_Paint(object sender, PaintEventArgs e)
        {

;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MedicalYes_CheckedChanged_1(object sender, EventArgs e)
        {
            if (MedicalYes.Checked)
            {
                MedicalCondition.Visible = true;
            }
        }

        private void MedicalCondition_TextChanged(object sender, EventArgs e)
        {

        }

        private void MedicalNo_CheckedChanged_1(object sender, EventArgs e)
        {
            if (MedicalNo.Checked)
            {
                MedicalCondition.Visible = false;
            }
        }
    }
}


