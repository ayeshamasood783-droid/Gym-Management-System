using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;

namespace Gym_Management_System
{
    public partial class MemberDashboard : Window
    {
        int userID;
        int memberID = 0;

        SqlConnection con = new SqlConnection(
        @"Data Source=desktop-jpjhjef;
        Initial Catalog=GymManagementDB;
        Integrated Security=True");

        public MemberDashboard(int uid)
        {
            InitializeComponent();
            userID = uid;
            LoadData();
        }

        public void LoadData()
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Members WHERE UserID=@uid", con);
                cmd.Parameters.AddWithValue("@uid", userID);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    memberID = Convert.ToInt32(dr["MemberID"]);
                    txtWelcome.Text = "Welcome " + dr["FirstName"];

                    // Load member's fitness goal into combobox
                    string fitnessGoal = dr["FitnessGoal"]?.ToString();
                    if (!string.IsNullOrEmpty(fitnessGoal))
                    {
                        LoadFitnessGoalIntoCombo(fitnessGoal);
                    }
                }
                dr.Close();
                con.Close();

                LoadWorkout();
                LoadDiet();
                LoadPayments();
                LoadAttendance();
                LoadInjuries();
                LoadRecoveryPlan();
                LoadAI();
                LoadStreakInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
                con.Close();
            }
        }

        // Load fitness goal into combobox
        void LoadFitnessGoalIntoCombo(string fitnessGoal)
        {
            try
            {
                foreach (ComboBoxItem item in cmbGoal.Items)
                {
                    if (item.Content.ToString().ToLower() == fitnessGoal.ToLower())
                    {
                        cmbGoal.SelectedItem = item;
                        break;
                    }
                }
            }
            catch (Exception ex) { }
        }

        void LoadWorkout()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                "SELECT PlanName, StartDate, EndDate FROM WorkoutPlans WHERE MemberID=@id", con);
                da.SelectCommand.Parameters.AddWithValue("@id", memberID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridWorkout.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex) { }
        }

        void LoadDiet()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                "SELECT PlanName, StartDate, EndDate FROM DietPlans WHERE MemberID=@id", con);
                da.SelectCommand.Parameters.AddWithValue("@id", memberID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridDiet.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex) { }
        }

        void LoadPayments()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT Amount, PaymentDate, Status, 
                         CASE WHEN DiscountApplied > 0 THEN CAST(DiscountApplied AS VARCHAR) + '% OFF' ELSE '' END AS Discount
                  FROM Payments WHERE MemberID=@id", con);
                da.SelectCommand.Parameters.AddWithValue("@id", memberID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridPayments.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex) { }
        }

        void LoadAttendance()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT Date, Status, 
                         CASE WHEN IsApproved = 1 THEN '✅ Approved' ELSE '⏳ Pending' END AS ApprovalStatus
                  FROM Attendance WHERE MemberID=@id ORDER BY Date DESC", con);
                da.SelectCommand.Parameters.AddWithValue("@id", memberID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridAttendance.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex) { }
        }

        void LoadInjuries()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                "SELECT InjuryType, Description, InjuryDate, RecoveryStatus FROM Injuries WHERE MemberID=@id", con);
                da.SelectCommand.Parameters.AddWithValue("@id", memberID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridInjuries.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex) { }
        }

        void LoadRecoveryPlan()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT i.InjuryType, r.ExerciseName, r.Instructions, r.DurationDays
                      FROM InjuryRecoveryPlans r
                      INNER JOIN Injuries i ON r.InjuryID = i.InjuryID
                      WHERE i.MemberID = @id", con);
                da.SelectCommand.Parameters.AddWithValue("@id", memberID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridRecovery.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex) { }
        }

        void LoadAI()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT RecommendationID, RecommendationType, 
                         RecommendationText,
                         CONVERT(VARCHAR, Date, 103) as Date 
                  FROM AIRecommendations WHERE MemberID=@id ORDER BY Date DESC", con);
                da.SelectCommand.Parameters.AddWithValue("@id", memberID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridAI.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex) { }
        }

        void LoadStreakInfo()
        {
            try
            {
                con.Open();
                string query = @"SELECT 
                                    ISNULL(ms.CurrentAttendanceDays, 0) AS AttendanceDays,
                                    ISNULL(ms.CurrentStreakMonths, 0) AS StreakMonths,
                                    ISNULL(ms.DiscountEligibleForNextMonth, 0) AS DiscountEligible
                                FROM MemberStreaks ms
                                WHERE ms.MemberID = @mid";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@mid", memberID);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int attendanceDays = Convert.ToInt32(dr["AttendanceDays"]);
                    int streakMonths = Convert.ToInt32(dr["StreakMonths"]);
                    bool discountEligible = Convert.ToBoolean(dr["DiscountEligible"]);

                    if (streakMonths > 0)
                    {
                        txtStreak.Text = $"🔥 {streakMonths} Month Streak!";
                        txtAttendanceStatus.Text = $"{attendanceDays} total days";
                    }
                    else if (attendanceDays > 0)
                    {
                        int daysNeeded = 30 - (attendanceDays % 30);
                        txtStreak.Text = $"📅 {attendanceDays} days completed";
                        txtAttendanceStatus.Text = $"{daysNeeded} more days to streak!";
                    }
                    else
                    {
                        txtStreak.Text = "Start Your Streak!";
                        txtAttendanceStatus.Text = "Mark attendance daily";
                    }

                    if (discountEligible)
                    {
                        txtDiscountStatus.Text = "🎉 40% OFF Next Month!";
                        streakCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981"));
                    }
                    else
                    {
                        txtDiscountStatus.Text = "";
                        streakCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E3A5F"));
                    }
                }
                dr.Close();

                // Check pending approvals
                SqlCommand pendingCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Attendance WHERE MemberID = @mid AND IsApproved = 0 AND Date <= GETDATE()", con);
                pendingCmd.Parameters.AddWithValue("@mid", memberID);
                int pendingCount = (int)pendingCmd.ExecuteScalar();

                if (pendingCount > 0)
                {
                    txtAttendanceStatus.Text = $"⏳ {pendingCount} day(s) pending approval";
                }

                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                txtStreak.Text = "Make a payment to start!";
            }
        }

        // ==================== AI RECOMMENDATIONS TAB METHODS ====================

        // Generate AI Diet Plan Button Click - Calls Real API
        private async void btnGenerateDiet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate inputs
                if (cmbGoal.SelectedItem == null)
                {
                    MessageBox.Show("Please select your fitness goal", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAge.Text))
                {
                    MessageBox.Show("Please enter your age", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtWeight.Text))
                {
                    MessageBox.Show("Please enter your weight", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtHeight.Text))
                {
                    MessageBox.Show("Please enter your height", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Get values from form
                string goal = (cmbGoal.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Overall Health";
                int age = int.Parse(txtAge.Text);
                double weight = double.Parse(txtWeight.Text);
                double height = double.Parse(txtHeight.Text);

                // Show loading state
                btnGenerateDiet.Content = "⏳ Calling AI API...";
                btnGenerateDiet.IsEnabled = false;
                txtResult.Text = "🤖 Connecting to Gemini AI...\n\nGenerating your personalized diet plan...\n\nPlease wait...";

                // Call Gemini API
                string result = await CallGeminiAPI(goal, age, weight, height);

                // Display result
                txtResult.Text = result;

                // Save to database
                SaveAIRecommendationToDatabase(result, goal, age, weight, height);

                // Refresh the history grid
                LoadAI();

                MessageBox.Show("AI Diet Plan generated and saved successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating diet plan: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtResult.Text = "❌ Error generating diet plan.\n\nError: " + ex.Message + "\n\nPlease check your internet connection and try again.";
            }
            finally
            {
                // Reset button state
                btnGenerateDiet.Content = "✨ Generate AI Diet Plan";
                btnGenerateDiet.IsEnabled = true;
            }
        }

        // Call Gemini API - Fixed Working Version
        private async Task<string> CallGeminiAPI(string goal, int age, double weight, double height)
        {
            try
            {
                // IMPORTANT: Get your free API key from https://aistudio.google.com/app/apikey
                string apiKey = "YOUR_GEMINI_API_KEY"; // REPLACE WITH YOUR ACTUAL API KEY
                string apiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent";

                // Create professional prompt for Gemini
                string prompt = $@"You are a professional nutritionist and diet planner. Generate a detailed personalized diet plan.

User Details:
- Fitness Goal: {goal}
- Age: {age} years
- Weight: {weight} kg
- Height: {height} cm

Please provide a complete diet plan with the following sections:

1. 📊 DAILY CALORIE INTAKE
2. 🍽️ COMPLETE MEAL PLAN (Breakfast, Lunch, Dinner, 2 Snacks)
3. 🥗 RECOMMENDED FOODS LIST
4. ❌ FOODS TO AVOID
5. 💧 HYDRATION SCHEDULE
6. 💪 WEEKLY MEAL PREP TIPS

Make it practical, personalized, and easy to follow. Use proper formatting with line breaks and emojis.";

                // Prepare request for Gemini API
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(60);

                    string jsonBody = JsonConvert.SerializeObject(requestBody);
                    string fullUrl = $"{apiUrl}?key={apiKey}";

                    var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Add("Accept", "application/json");

                    HttpResponseMessage response = await client.PostAsync(fullUrl, content);
                    string responseJson = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        dynamic result = JsonConvert.DeserializeObject(responseJson);

                        if (result.candidates != null && result.candidates.Count > 0)
                        {
                            string generatedText = result.candidates[0].content.parts[0].text;
                            return generatedText;
                        }
                        else
                        {
                            return "API returned empty response. Please try again.";
                        }
                    }
                    else
                    {
                        dynamic errorResponse = JsonConvert.DeserializeObject(responseJson);
                        string errorMessage = errorResponse?.error?.message ?? "Unknown error";
                        return $"API Error: {errorMessage}\n\nPlease check your API key and try again.";
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                return $"Network Error: Unable to connect to Gemini API.\n\n{ex.Message}\n\nPlease check your internet connection.";
            }
            catch (TaskCanceledException)
            {
                return "Timeout Error: API request took too long. Please try again.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        // Save AI recommendation to database
        private void SaveAIRecommendationToDatabase(string recommendation, string goal, int age, double weight, double height)
        {
            try
            {
                // Create full text with user details
                string fullText = $"🎯 Goal: {goal}\n📊 Age: {age} years\n⚖️ Weight: {weight} kg\n📏 Height: {height} cm\n\n{recommendation}";

                string query = @"
                    INSERT INTO AIRecommendations (MemberID, RecommendationType, RecommendationText, Date)
                    VALUES (@MemberID, 'Diet', @RecommendationText, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MemberID", memberID);
                cmd.Parameters.AddWithValue("@RecommendationText", fullText);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving AI recommendation: " + ex.Message);
            }
        }

        // 🔥 MARK ATTENDANCE - Member clicks this daily
        private void btnMarkAttendance_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                con.Open();
                DateTime today = DateTime.Now.Date;

                // Check if already marked today
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Attendance WHERE MemberID = @mid AND Date = @date", con);
                checkCmd.Parameters.AddWithValue("@mid", memberID);
                checkCmd.Parameters.AddWithValue("@date", today);
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    SqlCommand checkApprovedCmd = new SqlCommand(
                        "SELECT IsApproved FROM Attendance WHERE MemberID = @mid AND Date = @date", con);
                    checkApprovedCmd.Parameters.AddWithValue("@mid", memberID);
                    checkApprovedCmd.Parameters.AddWithValue("@date", today);
                    bool isApproved = Convert.ToBoolean(checkApprovedCmd.ExecuteScalar());

                    if (isApproved)
                    {
                        MessageBox.Show("✅ Your attendance for today is already approved!", "Already Approved",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("⏳ You already marked today's attendance. Waiting for admin approval!",
                            "Pending Approval", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    con.Close();
                    return;
                }

                // Insert new attendance (pending approval)
                SqlCommand insertCmd = new SqlCommand(
                    @"INSERT INTO Attendance (MemberID, Date, Status, IsApproved) 
                      VALUES (@mid, @date, 'Present', 0)", con);
                insertCmd.Parameters.AddWithValue("@mid", memberID);
                insertCmd.Parameters.AddWithValue("@date", today);
                insertCmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("✅ Attendance marked! Waiting for admin approval.\n\nStreak will update after approval.",
                    "Attendance Submitted", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadAttendance();
                LoadStreakInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                con.Close();
            }
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            LoadWorkout();
            LoadDiet();
            LoadPayments();
            LoadAttendance();
            LoadInjuries();
            LoadRecoveryPlan();
            LoadAI();
            LoadStreakInfo();
        }
    }
}