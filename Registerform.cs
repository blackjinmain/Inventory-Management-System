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
    public partial class Registerform : Form
    {
        public Registerform()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Registerform_Load(object sender, EventArgs e)
        {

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
        private void ClearFields()
        {
            Usernametb.Clear();
            Emailtb.Clear();
            Passwordtb.Clear();
            CityTB.Clear();
            Securityquestiontb.Clear();

        }
        private void RegisterButton_Click(object sender, EventArgs e)
        {
            // Input Validation
            string username = Usernametb.Text.Trim();
            string email = Emailtb.Text.Trim();
            string password = Passwordtb.Text.Trim();
            string cityName = CityTB.Text.Trim();
            string securityquestion = Securityquestiontb.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(cityName))
            {
                MessageBox.Show("City name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(securityquestion)) 
            {
                MessageBox.Show("Security Question cannot be empty.","Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Insert into the database
            string query = @"INSERT INTO Admin (Username, Email, Password, City, SecQues) 
                     VALUES (@Username, @Email, @Password, @CityName, @SecQues)";
            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        // Add parameters to prevent SQL Injection
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@CityName", cityName);
                        command.Parameters.AddWithValue("@SecQues", securityquestion);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Loginform loginform = new Loginform();
                            loginform.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Failed to register the user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            Hide();
            Loginform loginform = new Loginform();
            loginform.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
