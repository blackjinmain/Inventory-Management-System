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
    public partial class AddAdmins : Form
    {
        Admin _admin;
        public AddAdmins(Admin admin)
        {
            InitializeComponent();
            _admin = admin;
        }

        private bool ValidateInputs()
        {
            // Validate Username (Usernametb)
            if (string.IsNullOrWhiteSpace(Usernametb.Text))
            {
                MessageBox.Show("Please enter a valid username.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Usernametb.Focus();
                return false;
            }

            // Validate Password (Passwordtb)
            if (string.IsNullOrWhiteSpace(Passwordtb.Text))
            {
                MessageBox.Show("Please enter a valid password.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Passwordtb.Focus();
                return false;
            }

            // Password length check (Optional, if you want a minimum length)
            if (Passwordtb.Text.Length < 6)
            {
                MessageBox.Show("Password should be at least 6 characters long.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Passwordtb.Focus();
                return false;
            }

            // Validate City (Citytb)
            if (string.IsNullOrWhiteSpace(Emailtb.Text))
            {
                MessageBox.Show("Please enter a valid city.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Emailtb.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(Emailtb.Text))
            {
                MessageBox.Show("Email address cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Emailtb.Focus();
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(Emailtb.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Emailtb.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(SecQuestb.Text))
            {
                MessageBox.Show("Please Enter Security Question's Answer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SecQuestb.Focus();
                return false;
            }
            return true;
        }



        private void Usernametb_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddProductButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;
            string Username = Usernametb.Text;
            string Email = Emailtb.Text;
            string Password = Passwordtb.Text;
            string City = Citytb.Text;
            string SecQues = SecQuestb.Text;

            try
            {
                using (var conn = DatabaseCreator.GetConnection())
                {
                    conn.Open();
                    string query = "insert into Admin(Username,Email,Password,City, SecQues) Values" +
                        "(@Username,@Email,@Password,@City, @SecQues)";
                    using (SQLiteCommand cmd = new(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", Username);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Password", Password);
                        cmd.Parameters.AddWithValue("@City", City);
                        cmd.Parameters.AddWithValue("@SecQues", SecQues);

                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Admin added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _admin.LoadAdmins();
                    Close();
                }
            }
            catch (SQLiteException)
            {
                MessageBox.Show($"Admin Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddAdmins_Load(object sender, EventArgs e)
        {

        }

        private void Passwordtb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
