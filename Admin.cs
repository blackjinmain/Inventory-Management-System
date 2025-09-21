using IMS.Classes;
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
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            AdminListView.Columns.Add("Username", 150);
            AdminListView.Columns.Add("Password", 150);
            AdminListView.Columns.Add("Email", 200);
            AdminListView.Columns.Add("City", 150);
            AdminListView.Columns.Add("Security Question", 150);
            AdminListView.View = View.Details;
            AdminListView.FullRowSelect = true;
            LoadAdmins();
        }


        public void LoadAdmins(string searchQuery = "")
        {
            // Clear existing items in the ListView
            AdminListView.Items.Clear();

            // Define the query to fetch admins
            string query = @"SELECT Username, Password, Email, City, SecQues FROM Admin";


            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query += " WHERE Username LIKE @SearchQuery OR Password LIKE @SearchQuery OR Email LIKE @SearchQuery OR City LIKE @SearchQuery";
            }
            // List to hold admin objects
            List<AdminClass> admins = new();

            // Connect to the database
            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new(query, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(searchQuery))
                        {
                            command.Parameters.AddWithValue("@SearchQuery", "%" + searchQuery + "%");
                        }
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            // Read data and populate the admin list
                            while (reader.Read())
                            {
                                AdminClass admin = new AdminClass
                                {
                                    Username = reader["Username"].ToString(),
                                    Password = reader["Password"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    City = reader["City"].ToString(),
                                    SecQues = reader["SecQues"].ToString()
                                };
                                admins.Add(admin);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while loading admins: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Populate the ListView with admin data
            foreach (var admin in admins)
            {
                ListViewItem item = new(admin.Username);
                item.SubItems.Add(admin.Password);
                item.SubItems.Add(admin.Email);
                item.SubItems.Add(admin.City);
                item.SubItems.Add(admin.SecQues);
                AdminListView.Items.Add(item);
            }
        }


        private void AddProduct_Click(object sender, EventArgs e)
        {
            AddAdmins addAdmins = new AddAdmins(this);
            addAdmins.ShowDialog();
        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (AdminListView.SelectedItems.Count > 0)
            {
                // Get the selected row
                ListViewItem selectedItem = AdminListView.SelectedItems[0];

                // Extract values from the row
                string Username = AdminListView.SelectedItems[0].SubItems[0].Text; // First column (ProductName)
                string Password = AdminListView.SelectedItems[0].SubItems[1].Text; // Second column (Quantity)
                string Email = AdminListView.SelectedItems[0].SubItems[2].Text; // Third column (SupplierPrice)
                string City = AdminListView.SelectedItems[0].SubItems[3].Text;
                string SecQues = AdminListView.SelectedItems[0].SubItems[4].Text;// Fourth column (RetailPrice)

                // Open UpdateProductsForm with the extracted values
                UpdateAdminForm updateForm = new UpdateAdminForm(Username, Password, Email, City, SecQues);
                updateForm.ShowDialog();

                // Optionally, refresh the ListView after updating
                LoadAdmins();
            }
            else
            {
                MessageBox.Show("Please select an Admin to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (AdminListView.SelectedItems.Count > 0)
            {
                // Get the selected item
                ListViewItem selectedItem = AdminListView.SelectedItems[0];

                // Retrieve PurchaseId from the hidden column (column index 0)
                string Username = selectedItem.Text;
                // 'Text' is where the hidden ID is stored

                // Ask for confirmation before deleting
                var confirmResult = MessageBox.Show($"Are you sure you want to delete the Admin '{selectedItem.SubItems[1].Text}' from '{selectedItem.SubItems[2].Text}'?",
                    "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    // Perform the database delete operation
                    string deleteQuery = @"
                DELETE FROM Admin
                WHERE Username = @Username";

                    using (var connection = DatabaseCreator.GetConnection())
                    {
                        try
                        {
                            connection.Open();
                            using (SQLiteCommand command = new(deleteQuery, connection))
                            {
                                // Add parameters to prevent SQL injection
                                command.Parameters.AddWithValue("@Username", Username);

                                // Execute the delete command
                                int rowsAffected = command.ExecuteNonQuery();

                                // Check if a row was deleted
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Admin deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    LoadAdmins();//Refresh the ListView after deletion
                                }
                                else
                                {
                                    MessageBox.Show("Failed to delete the Admin. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"An error occurred while deleting the purchase: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a Admin record to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AdminListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = SearchAdmins.Text.Trim();
            LoadAdmins(searchQuery);
        }
    }
}
