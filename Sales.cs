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
    public partial class Sales : Form
    {
        private ContextMenuStrip contextMenu;
        public Sales()
        {
            InitializeComponent();
            SalesListView.Columns.Add("SaleId", 0);
            SalesListView.Columns.Add("Product Name", 150);
            SalesListView.Columns.Add("Category", 150);
            SalesListView.Columns.Add("Quantity", 100);
            SalesListView.Columns.Add("Price/Unit", 120);
            SalesListView.Columns.Add("Total Price", 120);
            SalesListView.Columns.Add("SaleDate", 150);
            SalesListView.View = View.Details;
            SalesListView.FullRowSelect = true;
            LoadSalesData();
            InitializeContextMenu();
        }
        private void ShowReceipt_Click(object sender, EventArgs e)
        {
            if (SalesListView.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = SalesListView.SelectedItems[0];
                int saleId = Convert.ToInt32(selectedItem.Tag);

                // Call method to fetch and display receipt details
                ShowReceiptDetails(saleId);
            }
            else
            {
                MessageBox.Show("Please select a sale record to view the receipt.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void ShowReceiptDetails(int saleId)
        {
            // Fetch receipt details from the database
            string query = @"
            SELECT SaleId, ProductName, Category, SQTY, RetailPrice, TotalPrice, SaleDate
            FROM SalesTable
            WHERE SaleId = @SaleId";

            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SaleId", saleId);

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string receipt = $"Receipt Details:\n\n" +
                                                 $"Sale ID: {reader["SaleId"]}\n" +
                                                 $"Product Name: {reader["ProductName"]}\n" +
                                                 $"Category: {reader["Category"]}\n" +
                                                 $"Quantity: {reader["SQTY"]}\n" +
                                                 $"Price/Unit: {reader["RetailPrice"]}\n" +
                                                 $"Total Price: {reader["TotalPrice"]}\n" +
                                                 $"Sale Date: {reader["SaleDate"]}";

                                MessageBox.Show(receipt, "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("No receipt found for the selected sale.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while fetching the receipt: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InitializeContextMenu()
        {
            contextMenu = new ContextMenuStrip();
            ToolStripMenuItem showReceiptItem = new ToolStripMenuItem("Show Receipt");
            contextMenu.Items.Add(showReceiptItem);

            showReceiptItem.Click += ShowReceipt_Click;

            // Assign the ContextMenuStrip to the ListView
            SalesListView.ContextMenuStrip = contextMenu;
        }
        private void AddProduct_Click(object sender, EventArgs e)
        {
            AddSales addsalesform = new AddSales(this);
            addsalesform.ShowDialog();
        }
        public void LoadSalesData(string searchQuery = "")
        {
            SalesListView.Items.Clear();

            string query = @"
            SELECT SaleId, ProductName, Category, SQTY, RetailPrice, TotalPrice , SaleDate
            FROM SalesTable";

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query += " WHERE ProductName LIKE @SearchQuery OR Category LIKE @SearchQuery OR SaleDate LIKE @SearchQuery";
            }

            List<SalesClass> sales = new List<SalesClass>();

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
                            while (reader.Read())
                            {
                                SalesClass sale = new SalesClass
                                {
                                    SaleId = Convert.ToInt32(reader["SaleId"]),
                                    ProductName = reader["ProductName"].ToString(),
                                    Category = reader["Category"].ToString(),
                                    Quantity = Convert.ToInt32(reader["SQTY"]),
                                    RetailPrice = Convert.ToDecimal(reader["RetailPrice"]),
                                    TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                                    SaleDate = reader.GetDateTime(6)
                                };
                                sales.Add(sale);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while loading sales: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            foreach (var sale in sales)
            {
                ListViewItem item = new ListViewItem(sale.SaleId.ToString());
                item.SubItems.Add(sale.ProductName);
                item.SubItems.Add(sale.Category);
                item.SubItems.Add(sale.Quantity.ToString());
                item.SubItems.Add(sale.RetailPrice.ToString("F2"));
                item.SubItems.Add(sale.TotalPrice.ToString("F2"));
                item.SubItems.Add(sale.SaleDate.ToString());
                item.Tag = sale.SaleId; SalesListView.Items.Add(item);
            }
        }


        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (SalesListView.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = SalesListView.SelectedItems[0];

                int saleId = Convert.ToInt32(selectedItem.Tag);
                var confirmResult = MessageBox.Show($"Are you sure you want to delete this sale?",
                    "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    string deleteQuery = "DELETE FROM SalesTable WHERE SaleId = @SaleId";

                    using (var connection = DatabaseCreator.GetConnection())
                    {
                        try
                        {
                            connection.Open();
                            using (SQLiteCommand command = new(deleteQuery, connection))
                            {
                                command.Parameters.AddWithValue("@SaleId", saleId);

                                int rowsAffected = command.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Sale deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    LoadSalesData();
                                }
                                else
                                {
                                    MessageBox.Show("Failed to delete the sale. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"An error occurred while deleting the sale: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a sale record to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SearchSalesTB_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = SearchSalesTB.Text.Trim();
            LoadSalesData(searchQuery);
        }

        private void SalesListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
