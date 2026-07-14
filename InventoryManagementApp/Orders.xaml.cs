using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace InventoryManagementApp
{
    public partial class Orders : Window
    {
        private int selectedId = -1;

        public Orders()
        {
            InitializeComponent();

            CreateOrdersTable();
            LoadProductNames();
            LoadOrders();
        }

        private void CreateOrdersTable()
        {
            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string sql = @"
                CREATE TABLE IF NOT EXISTS orders (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    product_name TEXT NOT NULL,
                    quantity INTEGER NOT NULL,
                    order_date TEXT NOT NULL
                );
                ";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.ExecuteNonQuery();
            }
        }

        private void LoadProductNames()
        {
            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string sql = "SELECT product_name FROM products";

                SqliteCommand command = new SqliteCommand(sql, connection);
                SqliteDataReader reader = command.ExecuteReader();

                productComboBox.Items.Clear();

                while (reader.Read())
                {
                    productComboBox.Items.Add(reader["product_name"].ToString());
                }
            }
        }

        private void LoadOrders()
        {
            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string sql = "SELECT * FROM orders";

                SqliteCommand command = new SqliteCommand(sql, connection);
                SqliteDataReader reader = command.ExecuteReader();

                DataTable table = new DataTable();
                table.Load(reader);

                ordersGrid.ItemsSource = table.DefaultView;
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (productComboBox.Text == "" || quantityTextBox.Text == "")
            {
                MessageBox.Show("商品名と数量を入力してください。");
                return;
            }

            int quantity = int.Parse(quantityTextBox.Text);

            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string insertSql = @"
                INSERT INTO orders(product_name, quantity, order_date)
                VALUES(@product_name, @quantity, @order_date);
                ";

                SqliteCommand insertCommand = new SqliteCommand(insertSql, connection);
                insertCommand.Parameters.AddWithValue("@product_name", productComboBox.Text);
                insertCommand.Parameters.AddWithValue("@quantity", quantity);
                insertCommand.Parameters.AddWithValue("@order_date", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                insertCommand.ExecuteNonQuery();

                string updateSql = @"
                UPDATE products
                SET stock = stock - @quantity
                WHERE product_name = @product_name;
                ";

                SqliteCommand updateCommand = new SqliteCommand(updateSql, connection);
                updateCommand.Parameters.AddWithValue("@quantity", quantity);
                updateCommand.Parameters.AddWithValue("@product_name", productComboBox.Text);
                updateCommand.ExecuteNonQuery();
            }

            LoadOrders();
            quantityTextBox.Text = "";
            MessageBox.Show("注文を追加し、在庫を更新しました。");
        }

        private void ordersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ordersGrid.SelectedItem is DataRowView row)
            {
                selectedId = Convert.ToInt32(row["id"]);

                productComboBox.Text = row["product_name"].ToString();
                quantityTextBox.Text = row["quantity"].ToString();
            }
        }

        private void UpdateOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("更新する注文を選択してください。");
                return;
            }

            if (productComboBox.Text == "" || quantityTextBox.Text == "")
            {
                MessageBox.Show("商品名と数量を入力してください。");
                return;
            }

            int newQuantity = int.Parse(quantityTextBox.Text);
            string newProductName = productComboBox.Text;

            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string selectSql = "SELECT product_name, quantity FROM orders WHERE id = @id;";

                SqliteCommand selectCommand = new SqliteCommand(selectSql, connection);
                selectCommand.Parameters.AddWithValue("@id", selectedId);

                SqliteDataReader reader = selectCommand.ExecuteReader();

                string oldProductName = "";
                int oldQuantity = 0;

                if (reader.Read())
                {
                    oldProductName = reader["product_name"].ToString();
                    oldQuantity = Convert.ToInt32(reader["quantity"]);
                }

                reader.Close();

                string restoreSql = @"
                UPDATE products
                SET stock = stock + @oldQuantity
                WHERE product_name = @oldProductName;
                ";

                SqliteCommand restoreCommand = new SqliteCommand(restoreSql, connection);
                restoreCommand.Parameters.AddWithValue("@oldQuantity", oldQuantity);
                restoreCommand.Parameters.AddWithValue("@oldProductName", oldProductName);
                restoreCommand.ExecuteNonQuery();

                string reduceSql = @"
                UPDATE products
                SET stock = stock - @newQuantity
                WHERE product_name = @newProductName;
                ";

                SqliteCommand reduceCommand = new SqliteCommand(reduceSql, connection);
                reduceCommand.Parameters.AddWithValue("@newQuantity", newQuantity);
                reduceCommand.Parameters.AddWithValue("@newProductName", newProductName);
                reduceCommand.ExecuteNonQuery();

                string updateSql = @"
                UPDATE orders
                SET product_name = @productName,
                    quantity = @quantity
                WHERE id = @id;
                ";

                SqliteCommand updateCommand = new SqliteCommand(updateSql, connection);
                updateCommand.Parameters.AddWithValue("@productName", newProductName);
                updateCommand.Parameters.AddWithValue("@quantity", newQuantity);
                updateCommand.Parameters.AddWithValue("@id", selectedId);
                updateCommand.ExecuteNonQuery();
            }

            LoadOrders();
            MessageBox.Show("注文を更新し、在庫も調整しました。");
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ordersGrid.Visibility = Visibility.Visible;

            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string sql = @"
                SELECT *
                FROM orders
                WHERE product_name LIKE @keyword
                OR order_date LIKE @keyword;
                ";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@keyword", "%" + searchTextBox.Text + "%");

                SqliteDataReader reader = command.ExecuteReader();

                DataTable table = new DataTable();
                table.Load(reader);

                ordersGrid.ItemsSource = table.DefaultView;
            }
        }

        private void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            ordersGrid.Visibility = Visibility.Visible;
            searchTextBox.Text = "";
            LoadOrders();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }

        private void DeleteOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("削除する注文を選択してください。");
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

            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string selectSql = "SELECT product_name, quantity FROM orders WHERE id = @id;";

                SqliteCommand selectCommand = new SqliteCommand(selectSql, connection);
                selectCommand.Parameters.AddWithValue("@id", selectedId);

                SqliteDataReader reader = selectCommand.ExecuteReader();

                string productName = "";
                int quantity = 0;

                if (reader.Read())
                {
                    productName = reader["product_name"].ToString();
                    quantity = Convert.ToInt32(reader["quantity"]);
                }

                reader.Close();

                string restoreStockSql = @"
                UPDATE products
                SET stock = stock + @quantity
                WHERE product_name = @productName;
                ";

                SqliteCommand restoreCommand = new SqliteCommand(restoreStockSql, connection);
                restoreCommand.Parameters.AddWithValue("@quantity", quantity);
                restoreCommand.Parameters.AddWithValue("@productName", productName);
                restoreCommand.ExecuteNonQuery();

                string deleteSql = "DELETE FROM orders WHERE id = @id;";

                SqliteCommand deleteCommand = new SqliteCommand(deleteSql, connection);
                deleteCommand.Parameters.AddWithValue("@id", selectedId);
                deleteCommand.ExecuteNonQuery();
            }

            LoadOrders();

            selectedId = -1;
            productComboBox.SelectedIndex = -1;
            quantityTextBox.Text = "";

            MessageBox.Show("注文を削除し、在庫を戻しました。");
        }
    }
}