using System;
using System.Data.SqlClient;
using System.Windows;

namespace Gym_Management_System
{
    public partial class TrainerLoginWindow : Window
    {
        public TrainerLoginWindow(int userId)
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection con = new SqlConnection(
                @"Data Source=desktop-jpjhjef; Initial Catalog=GymManagementDB; Integrated Security=True");

            con.Open();

            string query = "SELECT * FROM Users WHERE Username=@u AND PasswordHash=@p AND RoleID=3";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@u", txtUsername.Text);
            cmd.Parameters.AddWithValue("@p", txtPassword.Password);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                int userID = Convert.ToInt32(dr["UserID"]);

                dr.Close();  
                con.Close();  

                TrainerDashboard td = new TrainerDashboard(userID);
                td.Show();

                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Trainer Login");

                dr.Close();
                con.Close();
            }
        }
    }
}