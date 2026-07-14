using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Data.Sqlite;

namespace InventoryManagementApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CreateTable();
            //InsertUser();
        }
        private void visible_Checked(object sender, RoutedEventArgs e)
        {
            passwordText.Text = password.Password;

            password.Visibility = Visibility.Hidden;
            passwordText.Visibility = Visibility.Visible;
        }
        private void visible_Unchecked(object sender, RoutedEventArgs e)
        {
            password.Password = passwordText.Text;

            password.Visibility = Visibility.Visible;
            passwordText.Visibility = Visibility.Hidden;
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection =
                   new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
        SELECT COUNT(*)
        FROM users
        WHERE username = @username
        AND password = @password;
        ";

                SqliteCommand command =
                    new SqliteCommand(sql, connection);

                command.Parameters.AddWithValue("@username", userId.Text);
                command.Parameters.AddWithValue("@password", password.Password);

                long count = (long)command.ExecuteScalar();

                if (count > 0)
                {
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("IDまたはパスワードが違います");
                }
            }
        }
        private void InsertUser()
        {
            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection =
                   new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
        INSERT INTO users(id ,username , password)
        VALUES(1,'admin', '1234');
        ";

                SqliteCommand command =
                    new SqliteCommand(sql, connection);

                command.ExecuteNonQuery();

                connection.Close();
            }
        }
        private void CreateTable()
        {
            string connectionString = "Data Source=inventory.db";

            using (SqliteConnection connection =
                   new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
        CREATE TABLE IF NOT EXISTS users (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            username TEXT NOT NULL,
            password TEXT NOT NULL
        );
        ";

                SqliteCommand command =
                    new SqliteCommand(sql, connection);

                command.ExecuteNonQuery();

                connection.Close();
            }
        }
    }
}