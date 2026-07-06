using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Gym_Management_System
{
    public partial class AdminDashboard : Window
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=desktop-jpjhjef;
          Initial Catalog=GymManagementDB;
          Integrated Security=True");

        public AdminDashboard()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            LoadActiveMembers();
            LoadTotalTrainers();
            LoadMonthlyRevenue();
            LoadRecentMembers();
            LoadRecentPayments();
            LoadStreakNotifications();
            LoadPendingAttendance();
        }

        private void LoadActiveMembers()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Members";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                txtActiveMembers.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                con.Close();
            }
            catch
            {
                txtActiveMembers.Text = "0";
                con.Close();
            }
        }

        private void LoadTotalTrainers()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Trainers";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                txtTotalTrainers.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                con.Close();
            }
            catch
            {
                txtTotalTrainers.Text = "0";
                con.Close();
            }
        }

        private void LoadMonthlyRevenue()
        {
            try
            {
                string query = @"SELECT ISNULL(SUM(Amount),0) 
                                 FROM Payments 
                                 WHERE MONTH(PaymentDate)=MONTH(GETDATE()) 
                                 AND YEAR(PaymentDate)=YEAR(GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                object result = cmd.ExecuteScalar();
                decimal revenue = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                txtMonthlyRevenue.Text = "₨ " + revenue.ToString("N0");
                con.Close();
            }
            catch
            {
                txtMonthlyRevenue.Text = "₨ 0";
                con.Close();
            }
        }

        private void LoadRecentMembers()
        {
            try
            {
                string query = @"SELECT TOP 5 
                                 MemberID, FirstName, LastName, Phone, Email 
                                 FROM Members 
                                 ORDER BY MemberID DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridRecentMembers.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadRecentPayments()
        {
            try
            {
                string query = @"SELECT TOP 5 
                                p.PaymentID,
                                (m.FirstName + ' ' + m.LastName) AS MemberName,
                                p.Amount,
                                CONVERT(VARCHAR, p.PaymentDate, 103) AS PaymentDate,
                                p.PaymentMethod,
                                p.Status
                                FROM Payments p
                                INNER JOIN Members m ON p.MemberID = m.MemberID
                                ORDER BY p.PaymentID DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridRecentPayments.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 🔥 LOAD PENDING ATTENDANCE
        private void LoadPendingAttendance()
        {
            try
            {
                string query = @"SELECT 
                                    a.AttendanceID, 
                                    a.MemberID, 
                                    m.FirstName + ' ' + m.LastName AS MemberName,
                                    a.Date, 
                                    FORMAT(a.Date, 'dd MMM yyyy') AS FormattedDate
                                FROM Attendance a
                                INNER JOIN Members m ON a.MemberID = m.MemberID
                                WHERE a.IsApproved = 0 
                                ORDER BY a.Date ASC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                var pendingList = new List<PendingAttendance>();

                foreach (DataRow row in dt.Rows)
                {
                    pendingList.Add(new PendingAttendance
                    {
                        AttendanceID = Convert.ToInt32(row["AttendanceID"]),
                        MemberID = Convert.ToInt32(row["MemberID"]),
                        DisplayText = $"📅 {row["MemberName"]} - {row["FormattedDate"]}"
                    });
                }

                lstPendingAttendance.ItemsSource = pendingList;

                if (pendingList.Count == 0)
                {
                    txtNoPendingAttendance.Visibility = Visibility.Visible;
                    lstPendingAttendance.Visibility = Visibility.Collapsed;
                }
                else
                {
                    txtNoPendingAttendance.Visibility = Visibility.Collapsed;
                    lstPendingAttendance.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                txtNoPendingAttendance.Visibility = Visibility.Visible;
                lstPendingAttendance.Visibility = Visibility.Collapsed;
            }
        }

        // 🔥 APPROVE ATTENDANCE BUTTON CLICK
        private void btnApproveAttendance_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                int attendanceID = Convert.ToInt32(btn.Tag);

                con.Open();

                // Get MemberID
                SqlCommand getMemberCmd = new SqlCommand(
                    "SELECT MemberID FROM Attendance WHERE AttendanceID = @aid", con);
                getMemberCmd.Parameters.AddWithValue("@aid", attendanceID);
                int memberID = Convert.ToInt32(getMemberCmd.ExecuteScalar());

                // Approve attendance
                SqlCommand approveCmd = new SqlCommand(
                    @"UPDATE Attendance SET IsApproved = 1, ApprovedDate = GETDATE() 
                      WHERE AttendanceID = @aid", con);
                approveCmd.Parameters.AddWithValue("@aid", attendanceID);
                approveCmd.ExecuteNonQuery();

                // Update streak
                SqlCommand streakCmd = new SqlCommand("sp_UpdateStreakOnApproval", con);
                streakCmd.CommandType = CommandType.StoredProcedure;
                streakCmd.Parameters.AddWithValue("@MemberID", memberID);
                streakCmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("✅ Attendance approved! Streak updated.", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Refresh both lists
                LoadPendingAttendance();
                LoadStreakNotifications();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                con.Close();
            }
        }

        // 🔥 LOAD STREAK NOTIFICATIONS
        private void LoadStreakNotifications()
        {
            try
            {
                string query = @"SELECT 
                                    sh.HistoryID, 
                                    m.FirstName, 
                                    m.LastName, 
                                    sh.StreakMonth, 
                                    sh.AchievedDate
                                FROM StreakHistory sh
                                JOIN Members m ON sh.MemberID = m.MemberID
                                WHERE sh.AdminNotified = 0
                                ORDER BY sh.AchievedDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                var notifications = new List<StreakNotification>();

                foreach (DataRow row in dt.Rows)
                {
                    notifications.Add(new StreakNotification
                    {
                        HistoryID = Convert.ToInt32(row["HistoryID"]),
                        Message = $"🔥 {row["FirstName"]} {row["LastName"]} completed {row["StreakMonth"]} month streak! 🎉"
                    });
                }

                lstStreakNotifications.ItemsSource = notifications;

                if (notifications.Count == 0)
                {
                    txtNoStreakAlerts.Visibility = Visibility.Visible;
                    lstStreakNotifications.Visibility = Visibility.Collapsed;
                }
                else
                {
                    txtNoStreakAlerts.Visibility = Visibility.Collapsed;
                    lstStreakNotifications.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                txtNoStreakAlerts.Visibility = Visibility.Visible;
                lstStreakNotifications.Visibility = Visibility.Collapsed;
            }
        }

        // Helper Classes
        public class StreakNotification
        {
            public int HistoryID { get; set; }
            public string Message { get; set; }
        }

        public class PendingAttendance
        {
            public int AttendanceID { get; set; }
            public int MemberID { get; set; }
            public string DisplayText { get; set; }
        }

        private void RefreshDashboard()
        {
            LoadDashboardData();
        }

        private void btnMembers_Click(object sender, RoutedEventArgs e)
        {
            new MembersWindow().ShowDialog();
            RefreshDashboard();
        }

        private void btnTrainers_Click(object sender, RoutedEventArgs e)
        {
            new TrainersWindow().ShowDialog();
            RefreshDashboard();
        }

        private void btnMemberships_Click(object sender, RoutedEventArgs e)
        {
            new MembershipWindow().ShowDialog();
            RefreshDashboard();
        }

        private void btnPayments_Click(object sender, RoutedEventArgs e)
        {
            new PaymentWindow().ShowDialog();
            RefreshDashboard();
        }

        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            RefreshDashboard();
        }

        private void btnReports_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Reports feature coming soon!");
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Logout?", "Confirm",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                new MainWindow().Show();
                this.Close();
            }
        }

        private void btnAddMember_Click(object sender, RoutedEventArgs e)
        {
            new MembersWindow().ShowDialog();
            RefreshDashboard();
        }

        private void btnAddTrainer_Click(object sender, RoutedEventArgs e)
        {
            new TrainersWindow().ShowDialog();
            RefreshDashboard();
        }

        private void btnNewMembership_Click(object sender, RoutedEventArgs e)
        {
            new MembershipWindow().ShowDialog();
            RefreshDashboard();
        }

        private void btnRecordPayment_Click(object sender, RoutedEventArgs e)
        {
            new PaymentWindow().ShowDialog();
            RefreshDashboard();
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            RefreshDashboard();
        }
    }
}