using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace Gym_Management_System
{
    public partial class AddExercise : Window
    {
        int trainerID;

        SqlConnection con = new SqlConnection(
        @"Data Source=desktop-jpjhjef; Initial Catalog=GymManagementDB; Integrated Security=True");

        public AddExercise(int tid)
        {
            InitializeComponent();
            trainerID = tid;

            LoadWorkoutPlans();
        }

        // ✅ LOAD WORKOUT PLANS
        void LoadWorkoutPlans()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT WorkoutPlanID, PlanName FROM WorkoutPlans WHERE TrainerID=@id", con);

            da.SelectCommand.Parameters.AddWithValue("@id", trainerID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbWorkout.ItemsSource = dt.DefaultView;
            cmbWorkout.DisplayMemberPath = "PlanName";
            cmbWorkout.SelectedValuePath = "WorkoutPlanID";
        }

        // 🔥 AUTO FILTER WHEN WORKOUT SELECTED
        private void cmbWorkout_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbWorkout.SelectedValue == null) return;

            LoadExercisesSmart();
        }

        // ✅ SMART EXERCISE LOADING
        void LoadExercisesSmart()
        {
            try
            {
                con.Open();

                // 🔥 STEP 1: GET MEMBER
                SqlCommand cmdMember = new SqlCommand(
                    "SELECT MemberID FROM WorkoutPlans WHERE WorkoutPlanID=@wid", con);
                cmdMember.Parameters.AddWithValue("@wid", cmbWorkout.SelectedValue);

                int memberID = Convert.ToInt32(cmdMember.ExecuteScalar());

                // 🔥 STEP 2: CHECK INJURY
                SqlCommand cmdInjury = new SqlCommand(
                    "SELECT COUNT(*) FROM Injuries WHERE MemberID=@mid AND RecoveryStatus!='Recovered'", con);
                cmdInjury.Parameters.AddWithValue("@mid", memberID);

                int isInjured = Convert.ToInt32(cmdInjury.ExecuteScalar());

                DataTable dt = new DataTable();

                // 🔥 STEP 3: LOAD BASED ON CONDITION
                if (isInjured > 0)
                {
                    // ❌ injured → only safe
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT ExerciseName FROM Exercises WHERE IsInjurySafe = 1", con);
                    da.Fill(dt);

                    MessageBox.Show("⚠️ Member injured! Showing only safe exercises");
                }
                else
                {
                    // ✅ normal → all
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT ExerciseName FROM Exercises", con);
                    da.Fill(dt);
                }

                cmbExercise.ItemsSource = dt.DefaultView;
                cmbExercise.DisplayMemberPath = "ExerciseName";

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // ✅ SAVE
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbWorkout.SelectedValue == null ||
                    cmbExercise.Text == "" ||
                    txtSets.Text == "" ||
                    txtReps.Text == "")
                {
                    MessageBox.Show("Fill all fields ❗");
                    return;
                }

                con.Open();

                SqlCommand cmd = new SqlCommand("AddExerciseSmart", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@WorkoutPlanID", cmbWorkout.SelectedValue);
                cmd.Parameters.AddWithValue("@ExerciseName", cmbExercise.Text);
                cmd.Parameters.AddWithValue("@Sets", Convert.ToInt32(txtSets.Text));
                cmd.Parameters.AddWithValue("@Reps", Convert.ToInt32(txtReps.Text));

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Exercise Added Successfully ✅");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }
    }
}