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
    public partial class Categories : Form
    {
        public Categories()
        {
            InitializeComponent();
            CategoriesListView.Columns.Add("Product name", 200);
            CategoriesListView.View = View.Details;
            CategoriesListView.FullRowSelect = true;
            LoadCategories();
        }
        public void LoadCategories(string searchQuery = "")
        {
            try
            {
                CategoriesListView.Items.Clear();

                using (var conn = DatabaseCreator.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT CategoryName FROM CategoriesTable";
                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        query += " WHERE LOWER(CategoryName) LIKE @SearchQuery";
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(searchQuery))
                        {
                            cmd.Parameters.AddWithValue("@SearchQuery", "%" + searchQuery.ToLower() + "%");
                        }

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string categoryName = reader["CategoryName"].ToString();

                                ListViewItem item = new ListViewItem(categoryName);
                                CategoriesListView.Items.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading categories: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void Categories_Load(object sender, EventArgs e)
        {

        }

        private void AddProduct_Click(object sender, EventArgs e)
        {
            AddCategories addcategoriesform = new AddCategories(this);
            addcategoriesform.ShowDialog();
        }

        private void DeleteCategoriesButton_Click(object sender, EventArgs e)
        {
            if (CategoriesListView.SelectedItems.Count > 0)
            {
                                string selectedCategory = CategoriesListView.SelectedItems[0].Text;

                try
                {
                    using (var conn = DatabaseCreator.GetConnection())
                    {
                        conn.Open();

                                                string query = "DELETE FROM CategoriesTable WHERE CategoryName = @CategoryName";

                        using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@CategoryName", selectedCategory);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Category deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                                                LoadCategories();
                            }
                            else
                            {
                                MessageBox.Show("No category was deleted. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while deleting the category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a category to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void SearchCategories_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = SearchCategories.Text.Trim();             
            LoadCategories(searchQuery);
        }
    }
}
