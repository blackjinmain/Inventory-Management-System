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
    public partial class AddSales : Form
    {
        Sales sales1;
        public AddSales(Sales sale)
        {
            InitializeComponent();
            sales1 = sale;
            LoadProducts();
            QTYtb_TextChanged(this, EventArgs.Empty);
        }

        private bool ValidateProductSelection()
        {
            if (ProductsComboBox.SelectedIndex == -1 || string.IsNullOrWhiteSpace(ProductsComboBox.Text))
            {
                MessageBox.Show("Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool ValidateInputs()
        {
            // Validate Product Selection
            if (ProductsComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Category TextBox
            if (string.IsNullOrWhiteSpace(CategoryTextBox.Text))
            {
                MessageBox.Show("Category cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Price TextBox
            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Quantity TextBox
            if (!int.TryParse(QTYtb.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Check stock availability
            var selectedProduct = (dynamic)ProductsComboBox.SelectedItem;
            if (quantity > selectedProduct.Quantity)
            {
                MessageBox.Show("Insufficient stock for the selected quantity.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Total Price
            if (!decimal.TryParse(TotalPrice.Text, out decimal totalPrice) || totalPrice <= 0)
            {
                MessageBox.Show("Total price calculation error. Please check your inputs.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }


        private void LoadProducts()
        {
           
            string query = @"
        SELECT PID, ProductName, RetailPrice, CategoryName, PQTY, MinQTY
        FROM ProductsTable";

            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            ProductsComboBox.Items.Clear();
                            while (reader.Read())
                            {
                                int pid = Convert.ToInt32(reader["PID"]);
                                string productName = reader["ProductName"].ToString();
                                decimal price = Convert.ToDecimal(reader["RetailPrice"]);
                                string category = reader["CategoryName"].ToString();
                                int qty = Convert.ToInt32(reader["PQTY"]);
                                int minQty = Convert.ToInt32(reader["MinQTY"]);

                                ProductsComboBox.Items.Add(new
                                {
                                    ProductName = productName,
                                    PID = pid,
                                    Price = price,
                                    Category = category,
                                    Quantity = qty,
                                    MinQty = minQty
                                });
                            }
                        }
                    }

                    ProductsComboBox.DisplayMember = "ProductName";
                    ProductsComboBox.ValueMember = "PID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while loading products: {ex.Message}");
                }
            }
        }


        private void ProductsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ProductsComboBox.SelectedItem != null)
            {
                var selectedProduct = (dynamic)ProductsComboBox.SelectedItem;

                CategoryTextBox.Text = selectedProduct.Category;
                PriceTextBox.Text = selectedProduct.Price.ToString();

                int availableQty = selectedProduct.Quantity;
                int minQty = selectedProduct.MinQty;

                QTYtb.Text = "1";

            }
        }

        private void QTYtb_TextChanged(object sender, EventArgs e)
        {
            if (ProductsComboBox.SelectedItem != null && !string.IsNullOrEmpty(QTYtb.Text))
            {
                var selectedProduct = (dynamic)ProductsComboBox.SelectedItem;
                decimal pricePerUnit = selectedProduct.Price;
                int quantity = 0;

                if (int.TryParse(QTYtb.Text, out quantity))
                {
                    if (quantity <= selectedProduct.Quantity)
                    {
                        decimal totalPrice = pricePerUnit * quantity;
                        TotalPrice.Text = totalPrice.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Insufficient stock for the selected quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        TotalPrice.Clear();
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid quantity.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void UpdateStockLevel(int productId, int quantitySold)
        {
            string query = "UPDATE ProductsTable SET PQTY = PQTY - @QuantitySold WHERE PID = @ProductId";

            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new(query, connection))
                    {
                        command.Parameters.AddWithValue("@QuantitySold", quantitySold);
                        command.Parameters.AddWithValue("@ProductId", productId);

                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while updating stock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaleButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            if (ProductsComboBox.SelectedItem != null && int.TryParse(QTYtb.Text, out int quantity))
            {
                var selectedProduct = (dynamic)ProductsComboBox.SelectedItem;
                string category = CategoryTextBox.Text;
                string productName = selectedProduct.ProductName;
                decimal pricePerUnit = selectedProduct.Price;
                decimal totalPrice = Convert.ToDecimal(TotalPrice.Text);

                string query = @"
        INSERT INTO SalesTable (ProductName, SQTY,Category, SaleDate, TotalPrice, RetailPrice)
        VALUES (@ProductName, @SQTY, @Category, @SaleDate, @TotalPrice, @RetailPrice)";

                using (var connection = DatabaseCreator.GetConnection())
                {
                    try
                    {
                        connection.Open();
                        using (SQLiteCommand command = new(query, connection))
                        {
                            command.Parameters.AddWithValue("@ProductName", productName);
                            command.Parameters.AddWithValue("@SQTY", quantity);
                            command.Parameters.AddWithValue("@Category", category);
                            command.Parameters.AddWithValue("@SaleDate", DateTime.Now);
                            command.Parameters.AddWithValue("@TotalPrice", totalPrice);
                            command.Parameters.AddWithValue("@RetailPrice", pricePerUnit);

                            command.ExecuteNonQuery();
                        }

                        MessageBox.Show("Sale processed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UpdateStockLevel(selectedProduct.PID, quantity);
                        sales1.LoadSalesData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred while processing the sale: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void PriceTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddSales_Load(object sender, EventArgs e)
        {

        }
    }
}
