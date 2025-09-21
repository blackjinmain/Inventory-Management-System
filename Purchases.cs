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
    public partial class Purchases : Form
    {
        public Purchases()
        {
            InitializeComponent();
            PurchaseListView.Columns.Add("Id", 0);
            PurchaseListView.Columns.Add("Product Name", 150);
            PurchaseListView.Columns.Add("Supplier Name", 150);
            PurchaseListView.Columns.Add("Quantity", 100);
            PurchaseListView.Columns.Add("Supplier Price", 120);
            PurchaseListView.Columns.Add("Bill", 120);
            PurchaseListView.Columns.Add("Purchase Date", 150);
            PurchaseListView.View = View.Details;
            PurchaseListView.FullRowSelect = true;
            LoadPurchases();
        }
        public void LoadPurchases(string searchQuery = "")
        {
            // Clear existing items in the ListView
            PurchaseListView.Items.Clear();

            // Define the base query
            string query = @"
        SELECT PurchaseId, ProductName, SupplierName, PQTY, SupplierPrice, Bill, PurchaseDate 
        FROM PurchaseTable";

            // Modify the query if there is a search query
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query += " WHERE ProductName LIKE @SearchQuery OR SupplierName LIKE @SearchQuery OR PurchaseDate LIKE @SearchQuery";
            }

            // List to hold purchase objects
            List<PurchaseClass> purchases = new();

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
                            // Read data and populate the purchase list
                            while (reader.Read())
                            {
                                PurchaseClass purchase = new PurchaseClass
                                {
                                    Id = Convert.ToInt32(reader["PurchaseId"]),
                                    ProductName = reader["ProductName"].ToString(),
                                    SupplierName = reader["SupplierName"].ToString(),
                                    Quantity = Convert.ToInt32(reader["PQTY"]),
                                    SupplierPrice = Convert.ToDecimal(reader["SupplierPrice"]),
                                    Bill = Convert.ToDecimal(reader["Bill"]),
                                    PurchaseDate = Convert.ToDateTime(reader["PurchaseDate"])
                                };
                                purchases.Add(purchase);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while loading purchases: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Populate the ListView with purchase data
            foreach (var purchase in purchases)
            {
                ListViewItem item = new ListViewItem(purchase.Id.ToString());
                item.SubItems.Add(purchase.ProductName);
                item.SubItems.Add(purchase.SupplierName);
                item.SubItems.Add(purchase.Quantity.ToString());
                item.SubItems.Add(purchase.SupplierPrice.ToString());
                item.SubItems.Add(purchase.Bill.ToString());
                item.SubItems.Add(purchase.PurchaseDate.ToString("yyyy-MM-dd"));
                PurchaseListView.Items.Add(item);
            }
        }

        private void AddProduct_Click(object sender, EventArgs e)
        {
            Addpurchases addpurchasesform = new Addpurchases(this);
            addpurchasesform.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            // Check if an item is selected in the PurchaseListView
            if (PurchaseListView.SelectedItems.Count > 0)
            {
                // Get the selected item
                ListViewItem selectedItem = PurchaseListView.SelectedItems[0];

                // Retrieve PurchaseId from the hidden column (column index 0)
                int purchaseId = Convert.ToInt32(selectedItem.Text); // 'Text' is where the hidden ID is stored

                // Ask for confirmation before deleting
                var confirmResult = MessageBox.Show($"Are you sure you want to delete the purchase of '{selectedItem.SubItems[1].Text}' from '{selectedItem.SubItems[2].Text}'?",
                    "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    // Perform the database delete operation
                    string deleteQuery = @"
                DELETE FROM PurchaseTable 
                WHERE PurchaseId = @PurchaseId";

                    using (var connection = DatabaseCreator.GetConnection())
                    {
                        try
                        {
                            connection.Open();
                            using (SQLiteCommand command = new(deleteQuery, connection))
                            {
                                // Add parameters to prevent SQL injection
                                command.Parameters.AddWithValue("@PurchaseId", purchaseId);

                                // Execute the delete command
                                int rowsAffected = command.ExecuteNonQuery();

                                // Check if a row was deleted
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Purchase deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    LoadPurchases(); // Refresh the ListView after deletion
                                }
                                else
                                {
                                    MessageBox.Show("Failed to delete the purchase. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Please select a purchase record to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SearchPurchases_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = SearchPurchases.Text.Trim();
            LoadPurchases(searchQuery);
        }

        private void PurchaseListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}