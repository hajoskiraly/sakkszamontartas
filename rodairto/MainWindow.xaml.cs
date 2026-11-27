using MySql.Data.MySqlClient;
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

namespace rodairto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        string connectionString = " Server=localhost;Database=sakkszamontartas;Uid=root;Pwd=;";


       public void readall()
        {
            string query = "SELECT * FROM user";

            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commanddatabase = new MySqlCommand(query, databaseConnection);
            databaseConnection.Open();

            try
            {
                reader = commanddatabase.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32("id");
                        string email = reader.GetString("email");
                        string username = reader.GetString("username");
                        string password = reader.GetString("password");

                        richtextbox.AppendText($"ID: {id}, Email: {email}, Username: {username}, Password: {password}\n");

                    }
                }
                else
                {
                    MessageBox.Show("no sor");
                }
            }
            catch (Exception ex)
            {
                richtextbox.AppendText("cirkusz");
                MessageBox.Show(ex.Message);
            }
            reader.Close();
            databaseConnection.Close();

        }
        MySqlDataReader reader;
        private void connect_Click(object sender, RoutedEventArgs e)
        {
            readall();
        
        }

        private void addbutton_Click(object sender, RoutedEventArgs e)
        {
            string query = "INSERT INTO user (email, username, password) VALUES ('";
            query +=  emailtext.Text.Trim();
            query += "', '";
            query +=usernametext.Text.Trim();
            query += "', '";
            query += passwordtext.Text.Trim();
            query += "');";
             MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commanddatabase = new MySqlCommand(query, databaseConnection);
          
            try
            {
                databaseConnection.Open();
                commanddatabase.Prepare();
                commanddatabase.ExecuteNonQuery();
                databaseConnection.Close();
                richtextbox.Document.Blocks.Clear();
                readall();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}