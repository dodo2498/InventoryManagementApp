using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace InventoryManagementApp
{
    public partial class Customers : Window
    {
        private int selectedId = -1;

        public Customers()
        {
            InitializeComponent();

            CreateCustomersTable();
            LoadCustomers();
        }

        private void CreateCustomersTable()
        {
            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string sql = @"
                CREATE TABLE IF NOT EXISTS customers (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    customer_name TEXT NOT NULL,
                    phone TEXT NOT NULL,
                    address TEXT NOT NULL
                );
                ";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.ExecuteNonQuery();
            }
        }

        private void LoadCustomers()
        {
            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string sql = "SELECT * FROM customers";

                SqliteCommand command = new SqliteCommand(sql, connection);
                SqliteDataReader reader = command.ExecuteReader();

                DataTable table = new DataTable();
                table.Load(reader);

                customersGrid.ItemsSource = table.DefaultView;
            }
        }

        private void AddCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string sql = @"
                INSERT INTO customers(customer_name, phone, address)
                VALUES(@name, @phone, @address);
                ";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@name", customerNameTextBox.Text);
                command.Parameters.AddWithValue("@phone", phoneTextBox.Text);
                command.Parameters.AddWithValue("@address", addressTextBox.Text);

                command.ExecuteNonQuery();
            }

            LoadCustomers();
            MessageBox.Show("顧客を追加しました。");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }

        private void customersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (customersGrid.SelectedItem is DataRowView row)
            {
                selectedId = Convert.ToInt32(row["id"]);

                customerNameTextBox.Text = row["customer_name"].ToString();
                phoneTextBox.Text = row["phone"].ToString();
                addressTextBox.Text = row["address"].ToString();
            }
        }

        private void UpdateCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("更新する顧客を選択してください。");
                return;
            }

            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string sql = @"
        UPDATE customers
        SET customer_name = @name,
            phone = @phone,
            address = @address
        WHERE id = @id;
        ";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@name", customerNameTextBox.Text);
                command.Parameters.AddWithValue("@phone", phoneTextBox.Text);
                command.Parameters.AddWithValue("@address", addressTextBox.Text);
                command.Parameters.AddWithValue("@id", selectedId);

                command.ExecuteNonQuery();
            }

            LoadCustomers();
            MessageBox.Show("顧客情報を更新しました。");
        }

        private void DeleteCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("削除する顧客を選択してください。");
                return;
            }

            using (SqliteConnection connection =
                   new SqliteConnection("Data Source=inventory.db"))
            {
                connection.Open();

                string sql = "DELETE FROM customers WHERE id = @id;";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@id", selectedId);

                command.ExecuteNonQuery();
            }

            LoadCustomers();

            selectedId = -1;
            customerNameTextBox.Text = "";
            phoneTextBox.Text = "";
            addressTextBox.Text = "";

            MessageBox.Show("顧客を削除しました。");
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            customersGrid.Visibility = Visibility.Visible;

            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
        SELECT *
        FROM customers
        WHERE customer_name LIKE @keyword
        OR address LIKE @keyword
        OR phone LIKE @keyword;
        ";

                SqliteCommand command = new SqliteCommand(sql, connection);

                command.Parameters.AddWithValue(
                    "@keyword",
                    "%" + searchTextBox.Text + "%"
                );

                SqliteDataReader reader = command.ExecuteReader();

                DataTable table = new DataTable();
                table.Load(reader);

                customersGrid.ItemsSource = table.DefaultView;
            }
        }
        private void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            customersGrid.Visibility = Visibility.Visible;

            searchTextBox.Text = "";

            LoadCustomers();
        }
    }
}