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
    public partial class UpdateSupplierForm : Form
    {
        private string originalSupplierName;
        public UpdateSupplierForm(string supplierName, string contact, string email)
        {
            InitializeComponent();
            SupplierNameTB.Text = supplierName;
            ContactTB.Text = contact;
            EmailTB.Text = email;
            originalSupplierName = supplierName;
        }
        private void UpdateSupplier_Click(object sender, EventArgs e)
        {
            // Get updated values from the textboxes
            string newSupplierName = SupplierNameTB.Text.Trim();
            string newContact = ContactTB.Text.Trim();
            string newEmail = EmailTB.Text.Trim();

            if (string.IsNullOrWhiteSpace(newSupplierName) || string.IsNullOrWhiteSpace(newContact) || string.IsNullOrWhiteSpace(newEmail))
            {
                MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"UPDATE SuppliersTable 
                            SET SupplierName = @NewSupplierName, 
                            Contact = @NewContact, 
                            Email = @NewEmail 
                            WHERE SupplierName = @OriginalSupplierName";

            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NewSupplierName", newSupplierName);
                        command.Parameters.AddWithValue("@NewContact", newContact);
                        command.Parameters.AddWithValue("@NewEmail", newEmail);
                        command.Parameters.AddWithValue("@OriginalSupplierName", originalSupplierName);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Supplier updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Supplier update failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while updating the supplier: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
