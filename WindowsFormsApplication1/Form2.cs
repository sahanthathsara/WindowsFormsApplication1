using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form2 : Form
    {
        private SqlConnection conn = new SqlConnection("Data Source=DESKTOP-JA6P0F5\\SQLEXPRESS;Initial Catalog=Student;User ID=sa;Password=54321");

        public Form2()
        {
            InitializeComponent();
            LoadRegistrationNumbers();
        }

        // Load previously registered numbers into dropdown
        private void LoadRegistrationNumbers()
        {
            try
            {
                conn.Open();
                string query = "SELECT regNo FROM Registration";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cmbRegNo.Items.Clear(); // Clear existing items before adding new ones

                while (reader.Read())
                {
                    cmbRegNo.Items.Add(reader["regNo"].ToString());
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        // When a registration number is selected, fetch corresponding data
        private void cmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRegNo.SelectedItem == null) return;

            try
            {
                conn.Open();
                string query = "SELECT * FROM Registration WHERE regNo = @regNo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@regNo", cmbRegNo.SelectedItem.ToString());

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtFirstName.Text = reader["firstName"].ToString();
                    txtLastName.Text = reader["lastName"].ToString();
                    dtpDOB.Value = Convert.ToDateTime(reader["dateOfBirth"]);
                    string gender = reader["gender"].ToString();
                    if (gender == "Male")
                    {
                        rbMale.Checked = true;
                        rbFemale.Checked = false;
                    }
                    else if (gender == "Female")
                    {
                        rbFemale.Checked = true;
                        rbMale.Checked = false;
                    }
                    else
                    {
                        // In case the gender is neither "Male" nor "Female"
                        rbMale.Checked = false;
                        rbFemale.Checked = false;
                    }
                    txtAddress.Text = reader["address"].ToString();
                    txtEmail.Text = reader["email"].ToString();
                    txtMobilePhone.Text = reader["mobilePhone"].ToString();
                    txtHomePhone.Text = reader["homePhone"].ToString();
                    txtParentName.Text = reader["parentName"].ToString();
                    txtNIC.Text = reader["nic"].ToString();
                    txtContactNo.Text = reader["contactNo"].ToString();
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        // Insert New Record
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Validate all fields
            if (string.IsNullOrWhiteSpace(cmbRegNo.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtMobilePhone.Text) ||
                string.IsNullOrWhiteSpace(txtHomePhone.Text) ||
                string.IsNullOrWhiteSpace(txtParentName.Text) ||
                string.IsNullOrWhiteSpace(txtNIC.Text) ||
                string.IsNullOrWhiteSpace(txtContactNo.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Exit the method if any field is empty
            }

            // Validate that gender is selected
            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Exit the method if gender is not selected
            }

            try
            {
                conn.Open();
                string query = "INSERT INTO Registration (regNo, firstName, lastName, dateOfBirth, gender, address, email, mobilePhone, homePhone, parentName, nic, contactNo) VALUES (@regNo, @firstName, @lastName, @dob, @gender, @address, @email, @mobilePhone, @homePhone, @parentName, @nic, @contactNo)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@regNo", cmbRegNo.Text);
                cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@lastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@dob", dtpDOB.Value);
                cmd.Parameters.AddWithValue("@gender", rbMale.Checked ? "Male" : "Female");
                cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@mobilePhone", txtMobilePhone.Text);
                cmd.Parameters.AddWithValue("@homePhone", txtHomePhone.Text);
                cmd.Parameters.AddWithValue("@parentName", txtParentName.Text);
                cmd.Parameters.AddWithValue("@nic", txtNIC.Text);
                cmd.Parameters.AddWithValue("@contactNo", txtContactNo.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Registration Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRegistrationNumbers(); // Refresh dropdown list after inserting
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }


        // Update Existing Record
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRegNo.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Registration Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                conn.Open();
                string query = "UPDATE Registration SET firstName = @firstName, lastName = @lastName, dateOfBirth = @dob, gender = @gender, address = @address, email = @email, mobilePhone = @mobilePhone, homePhone = @homePhone, parentName = @parentName, nic = @nic, contactNo = @contactNo WHERE regNo = @regNo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@regNo", cmbRegNo.Text);
                cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@lastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@dob", dtpDOB.Value);
                cmd.Parameters.AddWithValue("@gender", rbMale.Checked ? "Male" : "Female");
                cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@mobilePhone", txtMobilePhone.Text);
                cmd.Parameters.AddWithValue("@homePhone", txtHomePhone.Text);
                cmd.Parameters.AddWithValue("@parentName", txtParentName.Text);
                cmd.Parameters.AddWithValue("@nic", txtNIC.Text);
                cmd.Parameters.AddWithValue("@contactNo", txtContactNo.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        // Delete Existing Record
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRegNo.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Registration Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var confirm = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    conn.Open();
                    string query = "DELETE FROM Registration WHERE regNo = @regNo";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@regNo", cmbRegNo.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Deleted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear the form fields
                    cmbRegNo.SelectedIndex = -1;
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtAddress.Clear();
                    txtEmail.Clear();
                    txtMobilePhone.Clear();
                    txtHomePhone.Clear();
                    txtParentName.Clear();
                    txtNIC.Clear();
                    txtContactNo.Clear();
                    rbMale.Checked = false;
                    //rbFemale.Checked = false;

                    LoadRegistrationNumbers(); // Refresh dropdown list
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        // Logout Button
        private void lnkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.Hide();  // Hide Form2 (Registration Form)

                Form1 loginForm = new Form1(); // Create new instance of Form1
                loginForm.Show(); // Show Login Form
            }
        }
        private void linkLabelExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                Application.Exit(); // Closes all forms and exits the application
            }
        }
    }
}
