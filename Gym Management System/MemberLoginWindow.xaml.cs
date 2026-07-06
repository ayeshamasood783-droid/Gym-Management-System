using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using System.Windows.Shapes;

namespace Gym_Management_System
{
    /// <summary>
    /// Interaction logic for MemberLoginWindow.xaml
    /// </summary>
    public partial class MemberLoginWindow : Window
    {
        public MemberLoginWindow(int userID)
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
           
            SqlConnection con = new SqlConnection(@"Data Source=desktop-jpjhjef;
    Initial Catalog=GymManagementDB; Integrated Security=True");

            con.Open();

            string query = "SELECT * FROM Users WHERE Username=@u AND PasswordHash=@p AND RoleID=2";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@u", txtUsername.Text);
            cmd.Parameters.AddWithValue("@p", txtPassword.Password);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                int userID = Convert.ToInt32(dr["UserID"]);

                MemberDashboard md = new MemberDashboard(userID);
                md.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Member Login");
            }

            con.Close();
        }
    
    }
}
