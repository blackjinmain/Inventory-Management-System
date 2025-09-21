using IMS.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IMS
{
    public partial class products : Form
    {
        private List<Products> allProducts = new List<Products>();
        public products()
        {
            InitializeComponent();
            ProductsListView.Columns.Add("Product Name", 150);
            ProductsListView.Columns.Add("Quantity", 120);
            ProductsListView.Columns.Add("Supplier Price", 120);
            ProductsListView.Columns.Add("Retail Price", 120);
            ProductsListView.Columns.Add("Minimum Quantity", 120);
            ProductsListView.Columns.Add("Category", 160);
            ProductsListView.View = View.Details;
            ProductsListView.FullRowSelect = true;
            LoadProducts();
        }
        public void LoadProducts(string searchQuery = "")
        {
                        ProductsListView.Items.Clear();

                        string query = @"
        SELECT ProductName, PQTY, SupplierPrice, RetailPrice, MinQty, CategoryName
        FROM ProductsTable";

                        if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query += " WHERE LOWER(ProductName) LIKE @SearchQuery OR LOWER(CategoryName) LIKE @SearchQuery OR LOWER(SupplierPrice) LIKE @SearchQuery OR LOWER(RetailPrice) LIKE @SearchQuery";
            }

            using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(searchQuery))
                        {
                            command.Parameters.AddWithValue("@SearchQuery", "%" + searchQuery.ToLower() + "%");
                        }

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            allProducts.Clear();

                            while (reader.Read())
                            {
                                Products product = new Products
                                {
                                    ProductName = reader["ProductName"].ToString(),
                                    QTY = reader["PQTY"] != DBNull.Value ? Convert.ToInt32(reader["PQTY"]) : 0,
                                    SupplierPrice = reader["SupplierPrice"] != DBNull.Value ? Convert.ToInt32(reader["SupplierPrice"]) : 0,
                                    RetailPrice = reader["RetailPrice"] != DBNull.Value ? Convert.ToInt32(reader["RetailPrice"]) : 0,
                                    MinQty = reader["MinQty"] != DBNull.Value ? Convert.ToInt32(reader["MinQty"]) : 0,
                                    Category = reader["CategoryName"]?.ToString()
                                };
                                allProducts.Add(product);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

                        PopulateListView(allProducts);
        }

        private void PopulateListView(List<Products> products)
        {
            foreach (var product in products)
            {
                ListViewItem item = new ListViewItem(product.ProductName);
                item.SubItems.Add(product.QTY.ToString());
                item.SubItems.Add(product.SupplierPrice.ToString());
                item.SubItems.Add(product.RetailPrice.ToString());
                item.SubItems.Add(product.MinQty.ToString());
                item.SubItems.Add(product.Category);

                                if (product.QTY < product.MinQty)
                {
                                        item.BackColor = Color.LightCoral;
                }

                                ProductsListView.Items.Add(item);
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AddProduct_Click(object sender, EventArgs e)
        {
            Addproduct addproduct = new(this);
            addproduct.ShowDialog();
        }

        private void ProductsListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
                        if (ProductsListView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

                        var selectedItem = ProductsListView.SelectedItems[0];
            string productName = selectedItem.Text; 
                        string query = "DELETE FROM ProductsTable WHERE ProductName = @ProductName";

                        using (var connection = DatabaseCreator.GetConnection())
            {
                try
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                                                command.Parameters.AddWithValue("@ProductName", productName);

                                                int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                                                        ProductsListView.Items.Remove(selectedItem);
                            MessageBox.Show("Product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadProducts();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete the product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (ProductsListView.SelectedItems.Count > 0)
            {
                                ListViewItem selectedItem = ProductsListView.SelectedItems[0];

                                string productName = selectedItem.Text;                 
                                int quantity = int.Parse(selectedItem.SubItems[1].Text);                    
                                decimal supplierPrice = decimal.Parse(selectedItem.SubItems[2].Text);                 
                                decimal retailPrice = decimal.Parse(selectedItem.SubItems[3].Text);                 
                                int minQty = int.Parse(selectedItem.SubItems[4].Text);                 
                                string category = selectedItem.SubItems[5].Text; 
                                UpdateProductForm updateForm = new UpdateProductForm(productName, quantity, supplierPrice, retailPrice, minQty, category);
                                updateForm.ShowDialog();

                                LoadProducts();
            }
            else
            {
                MessageBox.Show("Please select a product to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void products_Load(object sender, EventArgs e)
        {

        }

        private void SearchProductsBT_Click(object sender, EventArgs e)
        {

        }

        private void SearchProductsTB_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = SearchProductsTB.Text.Trim();
            LoadProducts(searchQuery);
        }
    }
}
