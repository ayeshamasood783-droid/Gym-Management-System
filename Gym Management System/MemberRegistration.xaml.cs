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
using System.Windows.Shapes;
using System.Data.SqlClient;

namespace Gym_Management_System
{
    /// <summary>
    /// Interaction logic for MemberRegistration.xaml
    /// </summary>
    public partial class MemberRegistration : Window
    {
        public MemberRegistration()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string connectionString =
           @"Data Source=desktop-jpjhjef;
            Initial Catalog=GymManagementDB;
            Integrated Security=True";

            SqlConnection con =
            new SqlConnection(connectionString);

            con.Open();

            // Insert User

            string userQuery =
            "INSERT INTO Users (Username, PasswordHash, RoleID) " +
            "VALUES (@Username, @Password, 3);" +
            "SELECT SCOPE_IDENTITY();";

            SqlCommand userCmd =
            new SqlCommand(userQuery, con);

            userCmd.Parameters.AddWithValue("@Username", txtEmail.Text);
            userCmd.Parameters.AddWithValue("@Password", "123");

            int userID =
            Convert.ToInt32(userCmd.ExecuteScalar());

            // Gender

            ComboBoxItem selectedGender =
            (ComboBoxItem)cmbGender.SelectedItem;

            string gender =
            selectedGender.Content.ToString();

            // Insert Member

            string memberQuery =
            "INSERT INTO Members " +
            "(UserID, FirstName, LastName, Gender, DOB, Phone, Email, FitnessGoal) " +
            "VALUES " +
            "(@UserID, @FirstName, @LastName, @Gender, @DOB, @Phone, @Email, @Goal)";

            SqlCommand memberCmd =
            new SqlCommand(memberQuery, con);

            memberCmd.Parameters.AddWithValue("@UserID", userID);

            memberCmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);

            memberCmd.Parameters.AddWithValue("@LastName", txtLastName.Text);

            memberCmd.Parameters.AddWithValue("@Gender", gender);

            memberCmd.Parameters.AddWithValue("@DOB", dpDOB.SelectedDate);

            memberCmd.Parameters.AddWithValue("@Phone", txtPhone.Text);

            memberCmd.Parameters.AddWithValue("@Email", txtEmail.Text);

            memberCmd.Parameters.AddWithValue("@Goal", txtGoal.Text);

            memberCmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Member Registered Successfully!");
        }
    }
}
