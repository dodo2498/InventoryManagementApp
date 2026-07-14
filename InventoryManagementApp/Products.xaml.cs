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
using Microsoft.Data.Sqlite;
using System.Data;

namespace InventoryManagementApp
{
    /// <summary>
    /// Products.xaml の相互作用ロジック
    /// </summary>
    public partial class Products : Window
    {
        private int selectedId = -1;
        public Products()
        {
            InitializeComponent();
            LoadProducts();
        }
        private void LoadProducts()
        {
            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT id, product_name, category, price, stock FROM products";

                SqliteCommand command = new SqliteCommand(sql, connection);
                SqliteDataReader reader = command.ExecuteReader();

                DataTable table = new DataTable();
                table.Load(reader);

                productsGrid.ItemsSource = table.DefaultView;
            }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();

            dashboard.Show();

            this.Close();
        }
        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
        INSERT INTO products(product_name, category, price, stock)
        VALUES(@name, @category, @price, @stock);
        ";

                SqliteCommand command = new SqliteCommand(sql, connection);

                command.Parameters.AddWithValue("@name", productNameTextBox.Text);
                command.Parameters.AddWithValue("@category", ((ComboBoxItem)categoryComboBox.SelectedItem).Content.ToString());
                command.Parameters.AddWithValue("@price", int.Parse(priceTextBox.Text));
                command.Parameters.AddWithValue("@stock", int.Parse(stockTextBox.Text));

                command.ExecuteNonQuery();
            }

            LoadProducts();

            MessageBox.Show("追加しました。");
        }
        private void productsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (productsGrid.SelectedItem is DataRowView row)
            {
                selectedId = Convert.ToInt32(row["id"]);

                productNameTextBox.Text = row["product_name"].ToString();

                categoryComboBox.Text = row["category"].ToString();

                priceTextBox.Text = row["price"].ToString();

                stockTextBox.Text = row["stock"].ToString();
            }
        }
        
        private void UpdateProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("商品を選択してください。");
                return;
            }

            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
        UPDATE products
        SET product_name = @name,
            category = @category,
            price = @price,
            stock = @stock
        WHERE id = @id;
        ";

                SqliteCommand command = new SqliteCommand(sql, connection);

                command.Parameters.AddWithValue("@name", productNameTextBox.Text);
                command.Parameters.AddWithValue("@category", categoryComboBox.Text);
                command.Parameters.AddWithValue("@price", int.Parse(priceTextBox.Text));
                command.Parameters.AddWithValue("@stock", int.Parse(stockTextBox.Text));
                command.Parameters.AddWithValue("@id", selectedId);

                command.ExecuteNonQuery();
            }

            LoadProducts();

            MessageBox.Show("更新しました。");
        }
      
        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("削除する商品を選択してください。");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "本当に削除しますか？",
                "確認",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = "DELETE FROM products WHERE id = @id;";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@id", selectedId);

                command.ExecuteNonQuery();
            }

            LoadProducts();

            selectedId = -1;
            productNameTextBox.Text = "";
            ((ComboBoxItem)categoryComboBox.SelectedItem).Content.ToString();
            priceTextBox.Text = "";
            stockTextBox.Text = "";

            MessageBox.Show("削除しました。");
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            productsGrid.Visibility = Visibility.Visible;

            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
        SELECT *
        FROM products
        WHERE product_name LIKE @keyword
        OR category LIKE @keyword;
        ";

                SqliteCommand command = new SqliteCommand(sql, connection);

                command.Parameters.AddWithValue(
                    "@keyword",
                    "%" + searchTextBox.Text + "%"
                );

                SqliteDataReader reader = command.ExecuteReader();

                DataTable table = new DataTable();
                table.Load(reader);

                productsGrid.ItemsSource = table.DefaultView;
            }
        }
        private void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            productsGrid.Visibility = Visibility.Visible;

            searchTextBox.Text = "";

            LoadProducts();
        }
    }

}
