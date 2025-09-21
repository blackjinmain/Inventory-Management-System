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
    public partial class UpdateAdminForm : Form
    {
        string originaladminname;
        public UpdateAdminForm(string Username, string Password, string Email, string City, string SecQues)
        {
            InitializeComponent();
            originaladminname = Username;
            Updateusernametb.Text = Username;
            Updatepasswordtb.Text = Password;
            Updateemailtb.Text = Email;
            Updatecitytb.Text = City;
            Updatesecuritytb.Text = SecQues;
        }

        private bool ValidateInputs()
        {
            // Validate Username (Usernametb)
            if (string.IsNullOrWhiteSpace(Updateusernametb.Text))
            {
                MessageBox.Show("Please enter a valid username.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Updateusernametb.Focus();
                return false;
            }

            // Validate Password (Passwordtb)
            if (string.IsNullOrWhiteSpace(Updatepasswordtb.Text))
            {
                MessageBox.Show("Please enter a valid password.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Updatepasswordtb.Focus();
                return false;
            }

            // Password length check (Optional, if you want a minimum length)
            if (Updatepasswordtb.Text.Length < 6)
            {
                MessageBox.Show("Password should be at least 6 characters long.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Updatepasswordtb.Focus();
                return false;
            }

            // Validate City (Citytb)
            if (string.IsNullOrWhiteSpace(Updateemailtb.Text))
            {
                MessageBox.Show("Please enter a valid city.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Updateemailtb.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Updateemailtb.Text))
            {
                MessageBox.Show("Email address cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Updateemailtb.Focus();
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(Updateemailtb.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Updateemailtb.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(Updatesecuritytb.Text))
            {
                MessageBox.Show("Email address cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Updatesecuritytb.Focus();
                return false;
            }

            return true;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void UpdateAdminForm_Load(object sender, EventArgs e)
        {

        }

        private void AddProductButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            // Collect updated values from fields
            string Username = Updateusernametb.Text.Trim();
            string Password = Updatepasswordtb.Text.Trim();
            string City = Updatecitytb.Text.Trim();
            string Email = Updateemailtb.Text.Trim();
            string SecQues = Updatesecuritytb.Text.Trim();



            // Update the product in the database
            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    string updateQuery = @"
                    UPDATE Admin
                    SET 
                    Username = @Username,
                    Password = @Password,
                    Email = @Email,
                    City = @City,
                    SecQues = @SecQues
                    WHERE Username = @originaladminname";

                    using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                    {
                        // Add parameters for the update query
                        updateCommand.Parameters.AddWithValue("@Username", Username);
                        updateCommand.Parameters.AddWithValue("@Password", Password);
                        updateCommand.Parameters.AddWithValue("@Email", Email);
                        updateCommand.Parameters.AddWithValue("@City", City);
                        updateCommand.Parameters.AddWithValue("@SecQues", SecQues);
                        updateCommand.Parameters.AddWithValue("@originaladminname", originaladminname);
                        // Pass original product name to match the row

                        int rowsAffected = updateCommand.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Admin updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close(); // Close the update form
                        }
                        else
                        {
                            MessageBox.Show("Failed to update the Admin. Ensure the Admin exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while updating the Admin: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
