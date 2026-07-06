using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.SqlClient;


namespace Gym_Management_System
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
          
            SqlConnection con = new SqlConnection(@"Data Source=desktop-jpjhjef;
    Initial Catalog=GymManagementDB; Integrated Security=True");

            con.Open();

            string query = "SELECT * FROM Users WHERE Username=@u AND PasswordHash=@p";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@u", txtUsername.Text);
            cmd.Parameters.AddWithValue("@p", txtPassword.Password);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                int role = Convert.ToInt32(dr["RoleID"]);
                int userID = Convert.ToInt32(dr["UserID"]);

                if (role == 1) // ADMIN
                {
                    AdminDashboard ad = new AdminDashboard();
                    ad.Show();
                }
                else if (role == 2) // MEMBER
                {
                    MemberLoginWindow m = new MemberLoginWindow(userID);
                    m.Show();
                }
                else if (role == 3) // TRAINER
                {
                    TrainerLoginWindow td = new TrainerLoginWindow(userID);
                    td.Show();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Login");
            }

            con.Close();
        
        }
    }
}
        
