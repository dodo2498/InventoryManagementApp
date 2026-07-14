using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace InventoryManagementApp
{
    /// <summary>
    /// Dashboard.xaml の相互作用ロジック
    /// </summary>
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            InitializeComponent();
            CreateProductsTable();
        }

        private void products_click(object sender, RoutedEventArgs e)
        {
            Products products = new();
            products.Show();

            this.Close();
        }

        private void orders_click(object sender, RoutedEventArgs e)
        {
            Orders orders = new();
            orders.Show();

            this.Close();
        }

        private void customers_click(object sender, RoutedEventArgs e)
        {
            Customers customers = new();
            customers.Show();

            this.Close();
        }

        private void home_click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            this.Close();
        }
    

    private void CreateProductsTable()
        {
            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
        CREATE TABLE IF NOT EXISTS products (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            product_name TEXT NOT NULL,
            category TEXT NOT NULL,
            price INTEGER NOT NULL,
            stock INTEGER NOT NULL
        );
        ";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.ExecuteNonQuery();
            }
        }
    }
}
