using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace Gym_Management_System
{
    public partial class AddDiet : Window
    {
        int trainerID;

        SqlConnection con = new SqlConnection(
        @"Data Source=desktop-jpjhjef;
        Initial Catalog=GymManagementDB;
        Integrated Security=True");

        public AddDiet(int tid)
        {
            InitializeComponent();
            trainerID = tid;
            LoadMembers();
        }

        void LoadMembers()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT MemberID, FirstName FROM Members WHERE TrainerID = @tid", con);

            da.SelectCommand.Parameters.AddWithValue("@tid", trainerID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No members assigned to you ❌");
            }

            cmbMember.ItemsSource = dt.DefaultView;
            cmbMember.DisplayMemberPath = "FirstName";
            cmbMember.SelectedValuePath = "MemberID";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbMember.SelectedValue == null ||
                txtPlanName.Text == "" ||
                dpStart.SelectedDate == null ||
                dpEnd.SelectedDate == null)
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            con.Open();

            SqlCommand checkCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Members WHERE MemberID=@m AND TrainerID=@t", con);

            checkCmd.Parameters.AddWithValue("@m", cmbMember.SelectedValue);
            checkCmd.Parameters.AddWithValue("@t", trainerID);

            int exists = (int)checkCmd.ExecuteScalar();
            if (exists == 0)
            {
                MessageBox.Show("Invalid member ❌");
                con.Close();
                return;
            }

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO DietPlans (MemberID, TrainerID, PlanName, StartDate, EndDate) " +
                "VALUES (@m,@t,@name,@start,@end)", con);

            cmd.Parameters.AddWithValue("@m", cmbMember.SelectedValue);
            cmd.Parameters.AddWithValue("@t", trainerID);
            cmd.Parameters.AddWithValue("@name", txtPlanName.Text);
            cmd.Parameters.AddWithValue("@start", dpStart.SelectedDate);
            cmd.Parameters.AddWithValue("@end", dpEnd.SelectedDate);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Diet Plan Added ✅");

            this.Close();
        }
    }
}