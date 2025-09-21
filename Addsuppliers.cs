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
    public partial class Addsuppliers : Form
    {
        private readonly Supplier _supplierForm;
      

        public Addsuppliers(Supplier supplierForm)
        {
            _supplierForm = supplierForm;   
            InitializeComponent();
        }

        private void Addsuppliers_Load(object sender, EventArgs e)
        {

        }
        private bool ValidateInput()
        {
            // Validate SupplierNameTB
            if (string.IsNullOrWhiteSpace(SupplierNameTB.Text))
            {
                MessageBox.Show("Supplier name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SupplierNameTB.Focus();
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(SupplierNameTB.Text, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Supplier name should only contain letters and spaces.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SupplierNameTB.Focus();
                return false;
            }

            // Validate ContactTB
            if (string.IsNullOrWhiteSpace(ContactTB.Text))
            {
                MessageBox.Show("Contact number cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ContactTB.Focus();
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(ContactTB.Text, @"^\d+$"))
            {
                MessageBox.Show("Contact number should only contain digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ContactTB.Focus();
                return false;
            }
            if (ContactTB.Text.Length < 10 || ContactTB.Text.Length > 15)
            {
                MessageBox.Show("Contact number must be between 10 and 15 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ContactTB.Focus();
                return false;
            }

            // Validate EmailTB
            if (string.IsNullOrWhiteSpace(EmailTB.Text))
            {
                MessageBox.Show("Email address cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                EmailTB.Focus();
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(EmailTB.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                EmailTB.Focus();
                return false;
            }

            // All fields are valid
            return true;
        }

        private void AddProductButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;
            string SupllierName = SupplierNameTB.Text;
            string Contact = (ContactTB.Text);
            string Email = EmailTB.Text;

            try
            {
                using (var conn = DatabaseCreator.GetConnection())
                {
                    conn.Open();
                    string query = @"insert into SuppliersTable(SupplierName,Contact,Email) Values
                        (@SupplierName,@Contact,@Email)";
                    using (SQLiteCommand cmd = new(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierName", SupllierName);
                        cmd.Parameters.AddWithValue("@Contact", Contact);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.ExecuteNonQuery();
                    }

                    _supplierForm.LoadSuppliers();

                    MessageBox.Show("Supplier added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
            }
            catch (SQLiteException)
            {
                MessageBox.Show($"Email or contact Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
