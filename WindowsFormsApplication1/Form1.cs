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

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) // Login Button
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (ValidateUser(username, password))
            {
                Form2 regForm = new Form2();
                this.Hide();
                regForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid Login Credentials,Invalid Username or Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to validate user credentials against the database
        private bool ValidateUser(string username, string password)
        {
            bool isValid = false;

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-JA6P0F5\\SQLEXPRESS;Initial Catalog=Student;User ID=sa;Password=54321"))
                {
                    conn.Open();

                    // Query to check if the username and password match
                    string query = "SELECT COUNT(*) FROM Users WHERE username = @username AND password = @password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    int count = (int)cmd.ExecuteScalar();

                    // If count > 0, credentials are valid
                    isValid = count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isValid;
        }

        private void button3_Click(object sender, EventArgs e) // Exit Button
        {
            var confirm = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtUsername.Clear(); // Clears the username textbox
            txtPassword.Clear(); // Clears the password textbox
        }

        private void grplogin_Enter(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
