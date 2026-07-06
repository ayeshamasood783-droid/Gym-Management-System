using System;
using System.Collections.Generic;
using System.Data;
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
    /// Interaction logic for MembershipWindow.xaml
    /// </summary>
    public partial class MembershipWindow : Window
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=desktop-jpjhjef;
        Initial Catalog=GymManagementDB;
        Integrated Security=True");

        int membershipID = 0;

        public MembershipWindow()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            SqlDataAdapter adapter =
            new SqlDataAdapter(
            "SELECT * FROM Memberships",
            con);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            dataGridMemberships.ItemsSource =
            dt.DefaultView;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            con.Open();

            string type =
            ((ComboBoxItem)cmbMembershipType.SelectedItem)
            .Content.ToString();

            string status =
            ((ComboBoxItem)cmbStatus.SelectedItem)
            .Content.ToString();

            string query =
            "INSERT INTO Memberships " +
            "(MemberID, MembershipType, StartDate, EndDate, Price, Status) " +
            "VALUES " +
            "(@MemberID, @MembershipType, @StartDate, @EndDate, @Price, @Status)";

            SqlCommand cmd =
            new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@MemberID",
            txtMemberID.Text);

            cmd.Parameters.AddWithValue("@MembershipType",
            type);

            cmd.Parameters.AddWithValue("@StartDate",
            dpStartDate.SelectedDate);

            cmd.Parameters.AddWithValue("@EndDate",
            dpEndDate.SelectedDate);

            cmd.Parameters.AddWithValue("@Price",
            txtPrice.Text);

            cmd.Parameters.AddWithValue("@Status",
            status);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Membership Added");

            LoadData();
        }

        private void dataGridMemberships_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridMemberships.SelectedItem != null)
            {
                DataRowView row =
                dataGridMemberships.SelectedItem as DataRowView;

                if (row != null)
                {
                    membershipID =
                    Convert.ToInt32(row["MembershipID"]);

                    txtMembershipID.Text =
                    row["MembershipID"].ToString();

                    txtMemberID.Text =
                    row["MemberID"].ToString();

                    txtPrice.Text =
                    row["Price"].ToString();

                    cmbMembershipType.Text =
                    row["MembershipType"].ToString();

                    cmbStatus.Text =
                    row["Status"].ToString();

                    dpStartDate.SelectedDate =
                    Convert.ToDateTime(row["StartDate"]);

                    dpEndDate.SelectedDate =
                    Convert.ToDateTime(row["EndDate"]);
                }
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            con.Open();

            string type =
            ((ComboBoxItem)cmbMembershipType.SelectedItem)
            .Content.ToString();

            string status =
            ((ComboBoxItem)cmbStatus.SelectedItem)
            .Content.ToString();

            string query =
            "UPDATE Memberships SET " +
            "MemberID=@MemberID, " +
            "MembershipType=@MembershipType, " +
            "StartDate=@StartDate, " +
            "EndDate=@EndDate, " +
            "Price=@Price, " +
            "Status=@Status " +
            "WHERE MembershipID=@MembershipID";

            SqlCommand cmd =
            new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@MembershipID",
            membershipID);

            cmd.Parameters.AddWithValue("@MemberID",
            txtMemberID.Text);

            cmd.Parameters.AddWithValue("@MembershipType",
            type);

            cmd.Parameters.AddWithValue("@StartDate",
            dpStartDate.SelectedDate);

            cmd.Parameters.AddWithValue("@EndDate",
            dpEndDate.SelectedDate);

            cmd.Parameters.AddWithValue("@Price",
            txtPrice.Text);

            cmd.Parameters.AddWithValue("@Status",
            status);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Membership Updated");

            LoadData();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            con.Open();

            string query =
            "DELETE FROM Memberships " +
            "WHERE MembershipID=@MembershipID";

            SqlCommand cmd =
            new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@MembershipID",
            membershipID);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Membership Deleted");

            LoadData();
        }
    }

}
