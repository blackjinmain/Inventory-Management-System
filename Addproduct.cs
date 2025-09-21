using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMS
{
    public partial class Addproduct : Form
    {
        products pros;
        public Addproduct(products pro)
        {
            InitializeComponent();
            pros = pro;
            LoadCategoriesComboBox();
            CategoryCB.SelectedIndex = 0;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();

        }
        private void LoadCategoriesComboBox()
        {
            try
            {
                CategoryCB.Items.Clear(); // Clear any existing items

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
                                CategoryCB.Items.Add(categoryName);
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

        private bool ValidateInputs()
        {
            // Validate Product Name
            if (string.IsNullOrWhiteSpace(ProductNametb.Text))
            {
                MessageBox.Show("Product Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ProductNametb.Text.All(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)))
            {
                MessageBox.Show("Product Name cannot contain special characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            // Validate Quantity
            if (!int.TryParse(QTYtb.Text, out int QTY) || QTY < 0)
            {
                MessageBox.Show("Quantity must be a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Supplier Price


            // Validate Retail Price
            if (!int.TryParse(RetailPricetb.Text, out int RetailPrice) || RetailPrice < 0)
            {
                MessageBox.Show("Retail Price must  valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(SupplierPricetb.Text, out int SupplierPrice) || SupplierPrice < 0 || SupplierPrice > RetailPrice)
            {
                MessageBox.Show("Supplier Price must be a valid number. or Must Be Less than Retail Price", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            

            // Validate Minimum Quantity
            if (!int.TryParse(MinimumQtytb.Text, out int MinQty) || MinQty < 0 || MinQty > QTY)
            {
                MessageBox.Show("Minimum Quantity must be a valid non-negative number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void AddProductButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;
            string ProductName = ProductNametb.Text;
            int QTY = Convert.ToInt32(QTYtb.Text);
            int SupplierPrice = Convert.ToInt32(SupplierPricetb.Text);
            int RetailPrice = Convert.ToInt32(RetailPricetb.Text);
            int MinQty = Convert.ToInt32(MinimumQtytb.Text);
            string categoryName = CategoryCB.Text;

            try
            {
                using (var conn = DatabaseCreator.GetConnection())
                {
                    conn.Open();
                    string query = "insert into ProductsTable(ProductName,PQTY,SupplierPrice,RetailPrice,MinQTy, CategoryName) Values" +
                        "(@ProductName,@PQTY,@SupplierPrice,@RetailPrice,@MinQTy,@CategoryName)";
                    using (SQLiteCommand cmd = new(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductName", ProductName);
                        cmd.Parameters.AddWithValue("@PQTY", QTY);
                        cmd.Parameters.AddWithValue("@SupplierPrice", SupplierPrice);
                        cmd.Parameters.AddWithValue("@RetailPrice", RetailPrice);
                        cmd.Parameters.AddWithValue("@MinQTy", MinQty);
                        cmd.Parameters.AddWithValue("@CategoryName", categoryName);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Product added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    pros.LoadProducts();
                    Close();
                }
            }
            catch (SQLiteException)
            {
                MessageBox.Show($"Product Already Exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void QTYtb_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void ProductNametb_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Addproduct_Load(object sender, EventArgs e)
        {

        }
    }
}
