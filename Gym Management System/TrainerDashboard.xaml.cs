using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace Gym_Management_System
{
    public partial class TrainerDashboard : Window
    {
        int userID;
        int trainerID = 0;

        SqlConnection con = new SqlConnection(
        @"Data Source=desktop-jpjhjef;
        Initial Catalog=GymManagementDB;
        Integrated Security=True");

        public TrainerDashboard(int uid)
        {
            InitializeComponent();
            userID = uid;
            LoadData();
        }

        // ✅ LOAD TRAINER INFO
        public void LoadData()
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "SELECT * FROM Trainers WHERE UserID=@uid", con);

            cmd.Parameters.AddWithValue("@uid", userID);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                trainerID = Convert.ToInt32(dr["TrainerID"]);
                txtWelcome.Text = "Welcome Trainer " + dr["FirstName"];
            }

            con.Close();

            // 🔥 LOAD ALL DATA
            LoadMembers();
            LoadWorkoutPlans();
            LoadDietPlans();
            LoadExercises();
            LoadInjuries();
        }

        // ✅ LOAD ONLY TRAINER'S MEMBERS
        void LoadMembers()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT FirstName, LastName, FitnessGoal FROM Members WHERE TrainerID=@id", con);

            da.SelectCommand.Parameters.AddWithValue("@id", trainerID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridMembers.ItemsSource = dt.DefaultView;
        }

        // ✅ LOAD WORKOUT WITH MEMBER NAME
        void LoadWorkoutPlans()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT m.FirstName + ' ' + m.LastName AS MemberName,
                  w.PlanName, w.StartDate, w.EndDate
                  FROM WorkoutPlans w
                  INNER JOIN Members m ON w.MemberID = m.MemberID
                  WHERE w.TrainerID = @id", con);

            da.SelectCommand.Parameters.AddWithValue("@id", trainerID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridWorkout.ItemsSource = dt.DefaultView;
        }

        // ✅ LOAD DIET WITH MEMBER NAME
        void LoadDietPlans()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT m.FirstName + ' ' + m.LastName AS MemberName,
                  d.PlanName, d.StartDate, d.EndDate
                  FROM DietPlans d
                  INNER JOIN Members m ON d.MemberID = m.MemberID
                  WHERE d.TrainerID = @id", con);

            da.SelectCommand.Parameters.AddWithValue("@id", trainerID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridDiet.ItemsSource = dt.DefaultView;
        }

        void LoadExercises()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT 
        m.FirstName + ' ' + m.LastName AS MemberName,
        w.PlanName,
        e.ExerciseName,
        e.Sets,
        e.Reps
         FROM WorkoutExercises e
         INNER JOIN WorkoutPlans w ON e.WorkoutPlanID = w.WorkoutPlanID
         INNER JOIN Members m ON w.MemberID = m.MemberID
        WHERE w.TrainerID = @id", con);

            da.SelectCommand.Parameters.AddWithValue("@id", trainerID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridExercise.ItemsSource = dt.DefaultView;
        }

        void LoadInjuries()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT m.FirstName + ' ' + m.LastName AS MemberName,
            i.InjuryType, i.Description, i.InjuryDate, i.RecoveryStatus
            FROM Injuries i
            INNER JOIN Members m ON i.MemberID = m.MemberID
            WHERE m.TrainerID = @id", con);

            da.SelectCommand.Parameters.AddWithValue("@id", trainerID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridInjury.ItemsSource = dt.DefaultView;
        }

        // ✅ ADD WORKOUT
        private void btnAddWorkout_Click(object sender, RoutedEventArgs e)
        {
            AddWorkout aw = new AddWorkout(trainerID);
            aw.ShowDialog();   // 🔥 IMPORTANT
            LoadWorkoutPlans(); // 🔥 refresh
        }

        // ✅ ADD DIET
        private void btnAddDiet_Click(object sender, RoutedEventArgs e)
        {
            AddDiet ad = new AddDiet(trainerID);
            ad.ShowDialog();   // 🔥 IMPORTANT
            LoadDietPlans();   // 🔥 refresh
        }

        // ✅ AUTO REFRESH WHEN WINDOW ACTIVE
        private void Window_Activated(object sender, EventArgs e)
        {
            LoadWorkoutPlans();
            LoadDietPlans();
            LoadExercises();
            LoadInjuries();
        }

        private void btnAddExercise_Click(object sender, RoutedEventArgs e)
        {
            AddExercise ex = new AddExercise(trainerID);
            ex.ShowDialog();
            LoadExercises();
        }

        private void btnAddInjury_Click(object sender, RoutedEventArgs e)
        {
            AddInjury ai = new AddInjury(trainerID);
            ai.ShowDialog();
            LoadInjuries();
        }
    
    }
}