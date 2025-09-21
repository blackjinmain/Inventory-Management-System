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
    public partial class DashBoard : Form
    {

        public DashBoard()
        {
            InitializeComponent();
            UpdateTotalSalesLabel();
            UpdateTodaysSalesLabel();
            UpdateTotalProfitLabel();
            UpdateTotalPurchase();
            UpdateTodayPurchase();
            UpdateTodayProfit();
        }

        public int CalculateTotalPurchase()
        {
            int totalPurchase = 0;

            // SQLite connection string
            string connectionString = "Data Source=IMS.db; Version=3;";

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    conn.Open();

                    // Define the SQL query to get the total sum of the 'Bill' column from the PurchaseTable
                    string query = "SELECT SUM(Bill) FROM PurchaseTable"; // Replace 'Bill' with your actual column name

                    // Create a command and execute the query
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        var result = cmd.ExecuteScalar(); // Executes the query and retrieves the result

                        // Check if result is null (if no data exists)
                        totalPurchase = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions
                    MessageBox.Show("Error calculating total purchase: " + ex.Message);
                }
            }

            return totalPurchase;
        }



        public int CalculateTodayPurchase()
        {
            int todayPurchase = 0;



            using (var conn = DatabaseCreator.GetConnection())
            {
                try
                {
                    conn.Open();
                    string todayDate = DateTime.Now.ToString("yyyy-MM-dd");

                    string query = "SELECT SUM(Bill) FROM PurchaseTable WHERE DATE(PurchaseDate) = @TodayDate";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TodayDate", todayDate);
                        var result = cmd.ExecuteScalar();
                        todayPurchase = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error calculating today's sales: " + ex.Message);
                }
            }

            return todayPurchase;
        }
        public int CalculateTotalSales()
        {
            int totalSales = 0;

            // SQLite connection string
            string connectionString = "Data Source = IMS.db ; Version = 3;";

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    conn.Open();

                    // Define the SQL query to get the total price sum from the Sales table
                    string query = "SELECT SUM(TotalPrice) FROM SalesTable"; // Replace "TotalPrice" with your column name

                    // Create a command and execute the query
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        var result = cmd.ExecuteScalar(); // Executes the query and retrieves the result

                        // Check if result is null (if no data exists)
                        totalSales = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions
                    MessageBox.Show("Error calculating total sales: " + ex.Message);
                }
            }

            return totalSales;
        }

        public int CalculateTodaysSales()
        {
            int todaySales = 0;



            using (var conn = DatabaseCreator.GetConnection())
            {
                try
                {
                    conn.Open();
                    string todayDate = DateTime.Now.ToString("yyyy-MM-dd");

                    string query = "SELECT SUM(TotalPrice) FROM SalesTable WHERE DATE(SaleDate) = @TodayDate";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TodayDate", todayDate);
                        var result = cmd.ExecuteScalar();
                        todaySales = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error calculating today's sales: " + ex.Message);
                }
            }

            return todaySales;
        }

        public int CalculateTotalProfit()
        {
            int totalProfit = 0;

            // SQLite connection string
            string connectionString = "Data Source=IMS.db; Version=3;";

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    conn.Open();

                    // SQL query to calculate total profit
                    string query = @"
                SELECT SUM((s.RetailPrice - p.SupplierPrice) * s.SQTY) AS TotalProfit
                FROM SalesTable s
                JOIN ProductsTable p ON s.ProductName = p.ProductName"; // Replace ProductName with the actual column used to identify the product in both tables

                    // Create a command and execute the query
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        var result = cmd.ExecuteScalar(); // Executes the query and retrieves the result

                        // Check if result is null (if no data exists)
                        totalProfit = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions
                    MessageBox.Show("Error calculating total profit: " + ex.Message);
                }
            }

            return totalProfit;
        }

        public int CalculateTodayProfit()
        {
            int todayProfit = 0;

            // SQLite connection string
            string connectionString = "Data Source=IMS.db; Version=3;";

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    conn.Open();
                    string todayDate = DateTime.Now.ToString("yyyy-MM-dd");
                    // SQL query to calculate today's profit
                    string query = @"
    SELECT SUM((s.RetailPrice - p.SupplierPrice) * s.SQTY) AS TodayProfit
    FROM SalesTable s
    JOIN ProductsTable p ON s.ProductName = p.ProductName
    WHERE DATE(s.SaleDate) = DATE(@TodayDate);";
                    // Filters sales to today's date

                    // Create a command and execute the query
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TodayDate", todayDate);
                        var result = cmd.ExecuteScalar(); // Executes the query and retrieves the result

                        // Check if result is null (if no data exists)
                        todayProfit = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions
                    MessageBox.Show("Error calculating today's profit: " + ex.Message);
                }
            }

            return todayProfit;
        }


        public void UpdateTotalSalesLabel()
        {
            int totalSales = CalculateTotalSales();  // Get the total sales value

            // Update the label's text to display the total sales
            SalesCount.Text = totalSales.ToString("C");
        }

        public void UpdateTodaysSalesLabel()
        {
            int todaySales = CalculateTodaysSales();
            TodaySalesCount.Text = todaySales.ToString("C");
        }

        public void UpdateTotalProfitLabel()
        {
            int TotalProfit = CalculateTotalProfit();  // Get the total profit value

            // Update the label's text to display total profit
            ProfitCount.Text = TotalProfit.ToString("C");
        }

        public void UpdateTotalPurchase()
        {
            int totalPurchase = CalculateTotalPurchase();  // Get the total sales value

            // Update the label's text to display the total sales
            PurchaseCount.Text = totalPurchase.ToString("C");
        }

        public void UpdateTodayPurchase()
        {
            int todayPurchase = CalculateTodayPurchase();  // Get the total sales value

            // Update the label's text to display the total sales
            TotalPurchaseCount.Text = todayPurchase.ToString("C");
        }

        public void UpdateTodayProfit()
        {
            int todayProfit = CalculateTodayProfit();
            TodayProfitCount.Text = todayProfit.ToString("C");
        }
        private void DashBoard_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TodayProfitCount_Click(object sender, EventArgs e)
        {

        }
    }
}
