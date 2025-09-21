using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Windows.Forms;

namespace IMS
{
    public static class DatabaseCreator
    {
        private static readonly string connectionString = @"Data Source = IMS.db ; Version = 3;";

        public static void InitializeDatabase()
        {

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "create table if not exists ProductsTable(" +
                   "PID integer primary key autoincrement," +
                   "ProductName text unique," +
                   "PQTY integer default 0," +
                   "SupplierPrice integer," +
                   "RetailPrice integer," +
                   "MinQTY integer," +
                   "CategoryName text)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }

                string query1 = "create table if not exists CategoriesTable(" +
                    "CategoryId integer primary key autoincrement," +
                    "CategoryName text not null);";

                using (var command = new SQLiteCommand(query1, connection))
                {
                    command.ExecuteNonQuery();
                }

                string query2 = "create table if not exists SuppliersTable(" +
                    "SupplierId integer primary key autoincrement," +
                    "SupplierName text not null," +
                    "Contact text unique not null ," +
                    "Email text unique not null);";
                
                using (var command = new SQLiteCommand(query2, connection))
                {
                    command.ExecuteNonQuery();
                }
                string query3 = @"
                CREATE TABLE IF NOT EXISTS PurchaseTable(
                PurchaseId INTEGER PRIMARY KEY AUTOINCREMENT,
                ProductName TEXT NOT NULL,
                SupplierName TEXT NOT NULL,
                PQTY INTEGER,
                PurchaseDate DATE DEFAULT CURRENT_TIMESTAMP,
                SupplierPrice INTEGER,
                Bill INTEGER);";
                using (var command = new SQLiteCommand(query3, connection))
                {
                    command.ExecuteNonQuery();
                }

                string query4 = @"
CREATE TABLE IF NOT EXISTS SalesTable(
    SaleId INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductName TEXT,
    SQTY INTEGER,
    Category TEXT,
    SaleDate DATE DEFAULT CURRENT_TIMESTAMP,    
    RetailPrice INTEGER,
    TotalPrice INTEGER);";

                using (var command = new SQLiteCommand(query4, connection))
                {
                    command.ExecuteNonQuery();
                }

                string query5 = @"
CREATE TABLE IF NOT EXISTS Admin(
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT UNIQUE,
    Password TEXT NOT NULL,
    Email TEXT  UNIQUE,
    City TEXT NOT NULL,
    SecQues TEXT
);";

                using (var command = new SQLiteCommand(query5, connection))
                {
                    command.ExecuteNonQuery();
                }
                connection.Close();
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}
