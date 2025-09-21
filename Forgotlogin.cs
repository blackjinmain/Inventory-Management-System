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
    public partial class Forgotlogin : Form
    {
        public Forgotlogin()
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

        private void Forgotlogin_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            string Username = Usernametb.Text.Trim();
            string Security = Securitytb.Text.Trim();

            // Input Validation
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Security))
            {
                MessageBox.Show("Username and Security Answer cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Query to validate user
            string query = @"SELECT COUNT(*) FROM Admin WHERE Username = @Username AND SecQues = @SecQues";

            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        // Add parameters to prevent SQL Injection
                        command.Parameters.AddWithValue("@Username", Username);
                        command.Parameters.AddWithValue("@SecQues", Security);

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
                            MessageBox.Show("Invalid Username or Security Answer.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Loginform form = new Loginform();
            form.ShowDialog();
        }
    }
}
