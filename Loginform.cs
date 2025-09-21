using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMS
{
    public partial class Loginform : Form
    {
        public Loginform()
        {
            InitializeComponent();
        }
        private void OpenDashboard()
        {
            // Example: Open a new form
            this.Hide();
            Form1 form = new Form1();
            form.ShowDialog();
            // Optional: Hide the login form
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var mail = new System.Net.Mail.MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            // Get input valuesv
            string email = Usernametb.Text.Trim();
            string password = Passwordtb.Text.Trim();

            // Input Validation
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Email and Password cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Query to validate user
            string query = @"SELECT COUNT(*) FROM Admin WHERE Email = @Email AND Password = @Password";

            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        // Add parameters to prevent SQL Injection
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Password", password);

                        // Execute the query
                        int userExists = Convert.ToInt32(command.ExecuteScalar());
                        if (userExists > 0)
                        {
                            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Redirect to next form or functionality
                            OpenDashboard();
                        }
                        else
                        {
                            MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Register_Click(object sender, EventArgs e)
        {
            this.Hide();
            Registerform registerform = new Registerform();
            registerform.ShowDialog();


        }

        private void forgotbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Forgotlogin forgotloginform = new Forgotlogin();
            forgotloginform.ShowDialog();
        }

        private void Loginform_Load(object sender, EventArgs e)
        {

        }
    }
}
