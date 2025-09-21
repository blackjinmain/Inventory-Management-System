using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using IMS.Classes;

namespace IMS
{
    public partial class Supplier : Form
    {

        public Supplier()
        {
            InitializeComponent();
            SuppliersListView.Columns.Add("Supplier Name", 200);
            SuppliersListView.Columns.Add("Contact", 200);
            SuppliersListView.Columns.Add("Email", 300);
            SuppliersListView.View = View.Details;
            SuppliersListView.FullRowSelect = true;
            LoadSuppliers();
        }
        public void LoadSuppliers(string searchQuery = "")
        {
            // Clear existing items in the ListView
            SuppliersListView.Items.Clear();

            // Define the base query
            string query = @"SELECT SupplierName, Contact, Email FROM SuppliersTable";

            // Modify the query if there is a search query
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query += " WHERE SupplierName LIKE @SearchQuery OR Contact LIKE @SearchQuery OR Email LIKE @SearchQuery";
            }

            // Connect to the database
            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(searchQuery))
                        {
                            command.Parameters.AddWithValue("@SearchQuery", "%" + searchQuery + "%");
                        }

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Add suppliers to the ListView
                                ListViewItem item = new(reader["SupplierName"].ToString());
                                item.SubItems.Add(reader["Contact"].ToString());
                                item.SubItems.Add(reader["Email"].ToString());
                                SuppliersListView.Items.Add(item);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while loading suppliers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void Supplier_Load(object sender, EventArgs e)
        {

        }

        private void AddProduct_Click(object sender, EventArgs e)
        {
            Addsuppliers addsuppliersForm = new Addsuppliers(this);
            addsuppliersForm.ShowDialog();
        }



        private void SuppliersListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (SuppliersListView.SelectedItems.Count > 0)
            {
                // Get selected supplier details
                string supplierName = SuppliersListView.SelectedItems[0].SubItems[0].Text; // Assuming column 0 is SupplierName
                string contact = SuppliersListView.SelectedItems[0].SubItems[1].Text;      // Assuming column 1 is Contact
                string email = SuppliersListView.SelectedItems[0].SubItems[2].Text;        // Assuming column 2 is Email

                // Open UpdateSupplierForm and pass data
                UpdateSupplierForm updateForm = new UpdateSupplierForm(supplierName, contact, email);
                updateForm.ShowDialog();

                // Refresh the ListView after update
                LoadSuppliers();
            }
            else
            {
                MessageBox.Show("Please select a supplier to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        private void DeleteSupplierFromDatabase(string supplierName)
        {
            string query = "DELETE FROM SuppliersTable WHERE SupplierName = @SupplierName";

            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupplierName", supplierName);
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Supplier deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Supplier not found in the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while deleting the supplier: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (SuppliersListView.SelectedItems.Count > 0)
            {
                // Get the selected supplier's ID or name
                string supplierName = SuppliersListView.SelectedItems[0].SubItems[0].Text; // Assuming the first column contains the supplier's name

                // Confirm deletion
                var confirmResult = MessageBox.Show($"Are you sure you want to delete supplier '{supplierName}'?",
                                                    "Confirm Delete",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirmResult == DialogResult.Yes)
                {
                    // Delete from database
                    DeleteSupplierFromDatabase(supplierName);

                    // Remove from ListView
                    LoadSuppliers();
                }
            }
            else
            {
                MessageBox.Show("Please select a supplier to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SearchSupplier_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = SearchSupplier.Text.Trim();
            LoadSuppliers(searchQuery);
        }
    }
}
