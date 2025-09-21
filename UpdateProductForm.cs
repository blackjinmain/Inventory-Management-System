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
    public partial class UpdateProductForm : Form
    {

        string OriginalProductName;
        public UpdateProductForm(string productName, int quantity, decimal supplierPrice, decimal retailPrice, int minQty, string category)
        {
            InitializeComponent();
            LoadCategoriesComboBox();
            OriginalProductName = productName;
            UpdateProductTB.Text = productName;
            UpdateProductQT.Text = quantity.ToString();
            UpdateProductSP.Text = supplierPrice.ToString();
            UpdateProductRP.Text = retailPrice.ToString();
            UpdateProductMQ.Text = minQty.ToString();
            UpdateCategoryCB.SelectedItem = category;
        }
        private void LoadCategoriesComboBox()
        {
            try
            {
                UpdateCategoryCB.Items.Clear(); // Clear any existing items

                using (var conn = DatabaseCreator.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT CategoryName FROM CategoriesTable";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string categoryName = reader["CategoryName"].ToString();

                                // Add the category name to the ComboBox
                                UpdateCategoryCB.Items.Add(categoryName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading categories into ComboBox: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private bool ValidateInputs()
        {
            // Validate Product Name
            if (string.IsNullOrWhiteSpace(UpdateProductTB.Text))
            {
                MessageBox.Show("Product Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Quantity
            if (!int.TryParse(UpdateProductQT.Text, out int QTY) || QTY < 0)
            {
                MessageBox.Show("Quantity must be a valid non-negative number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Supplier Price


            // Validate Retail Price
            if (!int.TryParse(UpdateProductRP.Text, out int RetailPrice) || RetailPrice < 0)
            {
                MessageBox.Show("Retail Price must be a valid non-negative number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(UpdateProductSP.Text, out int SupplierPrice) || SupplierPrice < 0 || SupplierPrice > RetailPrice)
            {
                MessageBox.Show("Supplier Price must be a valid non-negative number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Minimum Quantity
            if (!int.TryParse(UpdateProductMQ.Text, out int MinQty) || MinQty < 0)
            {
                MessageBox.Show("Minimum Quantity must be a valid non-negative number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void UpdateProductButton_Click(object sender, EventArgs e)
        {
            if(!ValidateInputs()) return;

            // Collect updated values from fields
            string updatedProductName = UpdateProductTB.Text.Trim();
            int updatedQuantity = int.Parse(UpdateProductQT.Text.Trim());
            decimal updatedSupplierPrice = decimal.Parse(UpdateProductSP.Text.Trim());
            decimal updatedRetailPrice = decimal.Parse(UpdateProductRP.Text.Trim());
            int updatedMinQty = int.Parse(UpdateProductMQ.Text.Trim());
            string updatedCategory = UpdateCategoryCB.SelectedItem.ToString();



            // Update the product in the database
            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    string updateQuery = @"
                UPDATE ProductsTable
                SET 
                    ProductName = @ProductName,
                    PQTY = @Quantity,
                    SupplierPrice = @SupplierPrice,
                    RetailPrice = @RetailPrice,
                    MinQty = @MinQty,
                    CategoryName = @CategoryName
                WHERE ProductName = @OriginalProductName";

                    using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                    {
                        // Add parameters for the update query
                        updateCommand.Parameters.AddWithValue("@ProductName", updatedProductName);
                        updateCommand.Parameters.AddWithValue("@Quantity", updatedQuantity);
                        updateCommand.Parameters.AddWithValue("@SupplierPrice", updatedSupplierPrice);
                        updateCommand.Parameters.AddWithValue("@RetailPrice", updatedRetailPrice);
                        updateCommand.Parameters.AddWithValue("@MinQty", updatedMinQty);
                        updateCommand.Parameters.AddWithValue("@CategoryName", updatedCategory);
                        updateCommand.Parameters.AddWithValue("@OriginalProductName", OriginalProductName); // Pass original product name to match the row

                        int rowsAffected = updateCommand.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close(); // Close the update form
                        }
                        else
                        {
                            MessageBox.Show("Failed to update the product. Ensure the product exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while updating the product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateProductForm_Load(object sender, EventArgs e)
        {

        }
    }
}
