using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace Gym_Management_System
{
    public partial class AddWorkout : Window
    {
        int trainerID;

        SqlConnection con = new SqlConnection(
        @"Data Source=desktop-jpjhjef;
        Initial Catalog=GymManagementDB;
        Integrated Security=True");

        public AddWorkout(int tid)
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
            try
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

                SqlCommand cmd = new SqlCommand(
                "INSERT INTO WorkoutPlans " +
                "(MemberID, TrainerID, PlanName, StartDate, EndDate) " +
                "VALUES (@m,@t,@name,@start,@end)", con);

                cmd.Parameters.AddWithValue("@m", cmbMember.SelectedValue);
                cmd.Parameters.AddWithValue("@t", trainerID);
                cmd.Parameters.AddWithValue("@name", txtPlanName.Text);
                cmd.Parameters.AddWithValue("@start", dpStart.SelectedDate);
                cmd.Parameters.AddWithValue("@end", dpEnd.SelectedDate);

                int rows = cmd.ExecuteNonQuery();

                con.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Workout Plan Added ✅");
                }
                else
                {
                    MessageBox.Show("Insert Failed ❌");
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}