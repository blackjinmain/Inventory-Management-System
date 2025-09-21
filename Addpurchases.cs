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
    public partial class Addpurchases : Form
    {
        Purchases purchases1;
        public Addpurchases(Purchases purchases)
        {
            InitializeComponent();
            purchases1 = purchases;
            LoadProductsComboxBox();
            ProductNameCB.SelectedIndex = 0;
            LoadSupplierComboxBox();
            SupplierNameCB.SelectedIndex = 0;
            ProductNameCB_SelectedIndexChanged(null, EventArgs.Empty);
        }

        private bool ValidateInputs()
        {
            // Validate Product Selection
            if (ProductNameCB.SelectedIndex == -1 || string.IsNullOrWhiteSpace(ProductNameCB.Text))
            {
                MessageBox.Show("Please select a valid product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ProductNameCB.Focus();
                return false;
            }

            // Validate Supplier Selection
            if (SupplierNameCB.SelectedIndex == -1 || string.IsNullOrWhiteSpace(SupplierNameCB.Text))
            {
                MessageBox.Show("Please select a valid supplier.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SupplierNameCB.Focus();
                return false;
            }

            // Validate Quantity Input
            if (string.IsNullOrWhiteSpace(QTYtb.Text) || !int.TryParse(QTYtb.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                QTYtb.Focus();
                return false;
            }

            // Validate Supplier Price Input
            if (string.IsNullOrWhiteSpace(SupplierPricetb.Text) || !decimal.TryParse(SupplierPricetb.Text, out decimal supplierPrice) || supplierPrice <= 0)
            {
                MessageBox.Show("Please enter a valid supplier price greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SupplierPricetb.Focus();
                return false;
            }

            // Validate Bill Calculation
            if (string.IsNullOrWhiteSpace(BillTB.Text) || !decimal.TryParse(BillTB.Text, out decimal bill) || bill <= 0)
            {
                MessageBox.Show("Bill amount is invalid. Please check the inputs.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BillTB.Focus();
                return false;
            }

            // If all validations pass
            return true;
        }


        private void LoadSupplierComboxBox()
        {
            try
            {
                SupplierNameCB.Items.Clear();
                using (var conn = DatabaseCreator.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT SupplierName FROM SuppliersTable";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string SupplierName = reader["SupplierName"].ToString();

                                SupplierNameCB.Items.Add(SupplierName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading Products into ComboBox: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void LoadProductsComboxBox()
        {
            try
            {
                ProductNameCB.Items.Clear();
                using (var conn = DatabaseCreator.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT ProductName FROM ProductsTable";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string ProductName = reader["ProductName"].ToString();

                                ProductNameCB.Items.Add(ProductName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading Products into ComboBox: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        //private bool ValidateInputs()
        //{
        //    if (string.IsNullOrWhiteSpace(QTYtb.Text) || !int.TryParse(QTYtb.Text, out int quantity) || quantity <= 0)
        //    {
        //        MessageBox.Show("Please enter a valid quantity greater than 0.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        QTYtb.Focus();
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(SupplierPricetb.Text) || !decimal.TryParse(SupplierPricetb.Text, out decimal supplierPrice) || supplierPrice <= 0)
        //    {
        //        MessageBox.Show("Please enter a valid supplier price greater than 0.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        SupplierPricetb.Focus();
        //        return false;
        //    }

        //    if (string.IsNullOrWhiteSpace(BillTB.Text) || !decimal.TryParse(BillTB.Text, out decimal retailPrice) || retailPrice <= 0)
        //    {
        //        MessageBox.Show("Please enter a valid retail price greater than 0.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        BillTB.Focus();
        //        return false;
        //    }

        //    return true;
        //}

        private void RetailPricetb_TextChanged(object sender, EventArgs e)
        {

        }

        private void Addpurchases_Load(object sender, EventArgs e)
        {

        }

        private void ProductNameCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ProductNameCB.SelectedItem != null)
            {
                string selectedProduct = ProductNameCB.SelectedItem.ToString();

                using (var connection = DatabaseCreator.GetConnection())
                {
                    try
                    {
                        connection.Open();
                        string query = "SELECT SupplierPrice FROM ProductsTable WHERE ProductName = @ProductName";
                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@ProductName", selectedProduct);
                            object result = command.ExecuteScalar();

                            if (result != null)
                            {
                                SupplierPricetb.Text = result.ToString();
                                if (QTYtb.Text != "")
                                {
                                    int quantity = Convert.ToInt32(QTYtb.Text);
                                    int unitPrice = Convert.ToInt32(SupplierPricetb.Text);
                                    BillTB.Text = (quantity * unitPrice).ToString();
                                }
                                else BillTB.Clear();
                            }
                            else
                            {
                                SupplierPricetb.Text = "N/A";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error retrieving price: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AddProductButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;
            string productName = ProductNameCB.SelectedItem.ToString();
            string supplierName = SupplierNameCB.SelectedItem.ToString();
            int quantity = Convert.ToInt32(QTYtb.Text);
            decimal supplierPrice = Convert.ToDecimal(SupplierPricetb.Text);
            decimal bill = Convert.ToDecimal(BillTB.Text);

            string insertQuery = @"
        INSERT INTO PurchaseTable (ProductName, SupplierName, PQTY, SupplierPrice, Bill) VALUES
        (@ProductName, @SupplierName, @PQTY, @SupplierPrice, @Bill)";

            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@PQTY", quantity);
                        command.Parameters.AddWithValue("@SupplierPrice", supplierPrice);
                        command.Parameters.AddWithValue("@Bill", bill);
                        command.Parameters.AddWithValue("@ProductName", productName);
                        command.Parameters.AddWithValue("@SupplierName", supplierName);
                        command.ExecuteNonQuery();
                    }

                    string updateQuery = @"
                UPDATE ProductsTable 
                SET PQTY = PQTY + @Quantity
                WHERE ProductName = @ProductName";

                    using (SQLiteCommand command = new(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.Parameters.AddWithValue("@ProductName", productName);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Purchase added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    purchases1.LoadPurchases();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while adding purchase: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void QTYtb_TextChanged(object sender, EventArgs e)
        {
            if (QTYtb.Text != "")
            {
                double quantity = Convert.ToInt64(QTYtb.Text);
                double unitPrice = Convert.ToInt64(SupplierPricetb.Text);
                BillTB.Text = (quantity * unitPrice).ToString();
            }
            else BillTB.Clear();
        }

        private void QTYtb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void SupplierPricetb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
