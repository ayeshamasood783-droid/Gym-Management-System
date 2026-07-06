using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Gym_Management_System
{
    public partial class MembersWindow : Window
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=desktop-jpjhjef;
        Initial Catalog=GymManagementDB;
        Integrated Security=True");

        int memberID = 0;

        public MembersWindow()
        {
            InitializeComponent();
            LoadData();
            LoadTrainers(); // 🔥 IMPORTANT
        }

        // ✅ LOAD MEMBERS
        public void LoadData()
        {
            SqlDataAdapter adapter = new SqlDataAdapter(
            "SELECT * FROM Members", con);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dataGridMembers.ItemsSource = dt.DefaultView;
        }

        // ✅ LOAD TRAINERS INTO COMBO
        void LoadTrainers()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT TrainerID, FirstName FROM Trainers", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbTrainer.ItemsSource = dt.DefaultView;
            cmbTrainer.DisplayMemberPath = "FirstName";
            cmbTrainer.SelectedValuePath = "TrainerID";
        }

        // ✅ ADD MEMBER
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtFirstName.Text == "" || txtEmail.Text == "")
                {
                    MessageBox.Show("Fill required fields");
                    return;
                }

                con.Open();

                string gender = (cmbGender.SelectedItem as ComboBoxItem)?.Content.ToString();
                string goal = (cmbGoal.SelectedItem as ComboBoxItem)?.Content.ToString();

                int trainerID = cmbTrainer.SelectedValue != null
                    ? Convert.ToInt32(cmbTrainer.SelectedValue)
                    : 0;

                SqlCommand cmd = new SqlCommand("AddMemberWithUser", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Password", "123");
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@Gender", gender ?? "");
                cmd.Parameters.AddWithValue("@DOB", dpDOB.SelectedDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Goal", goal ?? "");
                cmd.Parameters.AddWithValue("@TrainerID", trainerID == 0 ? (object)DBNull.Value : trainerID);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Member Added Successfully ✅");

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }
        // ✅ SELECT ROW
        private void dataGridMembers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridMembers.SelectedItem != null)
            {
                DataRowView row = dataGridMembers.SelectedItem as DataRowView;

                if (row != null)
                {
                    memberID = Convert.ToInt32(row["MemberID"]);

                    txtMemberID.Text = row["MemberID"].ToString();
                    txtFirstName.Text = row["FirstName"].ToString();
                    txtLastName.Text = row["LastName"].ToString();
                    txtPhone.Text = row["Phone"].ToString();
                    txtEmail.Text = row["Email"].ToString();

                    cmbGender.Text = row["Gender"].ToString();
                    cmbGoal.Text = row["FitnessGoal"].ToString();

                    // 🔥 NULL SAFE DOB
                    if (row["DOB"] != DBNull.Value)
                        dpDOB.SelectedDate = Convert.ToDateTime(row["DOB"]);
                    else
                        dpDOB.SelectedDate = null;

                    // 🔥 TRAINER SELECT
                    if (row["TrainerID"] != DBNull.Value)
                        cmbTrainer.SelectedValue = Convert.ToInt32(row["TrainerID"]);
                    else
                        cmbTrainer.SelectedIndex = -1;
                }
            }
        }

        // ✅ UPDATE
        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                con.Open();

                string gender = (cmbGender.SelectedItem as ComboBoxItem)?.Content.ToString();
                string goal = (cmbGoal.SelectedItem as ComboBoxItem)?.Content.ToString();

                int trainerID = cmbTrainer.SelectedValue != null
                    ? Convert.ToInt32(cmbTrainer.SelectedValue)
                    : 0;

                string query = @"UPDATE Members SET
                FirstName=@fn,
                LastName=@ln,
                Gender=@g,
                DOB=@dob,
                Phone=@ph,
                Email=@em,
                FitnessGoal=@goal,
                TrainerID=@tid
                WHERE MemberID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", memberID);
                cmd.Parameters.AddWithValue("@fn", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@ln", txtLastName.Text);
                cmd.Parameters.AddWithValue("@g", gender ?? "");
                cmd.Parameters.AddWithValue("@dob", dpDOB.SelectedDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ph", txtPhone.Text);
                cmd.Parameters.AddWithValue("@em", txtEmail.Text);
                cmd.Parameters.AddWithValue("@goal", goal ?? "");
                cmd.Parameters.AddWithValue("@tid", trainerID == 0 ? (object)DBNull.Value : trainerID);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Member Updated ✅");

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // ✅ DELETE
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (memberID == 0)
                {
                    MessageBox.Show("Select member first");
                    return;
                }

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "DELETE FROM Members WHERE MemberID=@id", con);

                cmd.Parameters.AddWithValue("@id", memberID);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Deleted ✅");

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // ✅ CLEAR
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        void ClearFields()
        {
            txtMemberID.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            cmbGender.SelectedIndex = -1;
            cmbGoal.SelectedIndex = -1;
            cmbTrainer.SelectedIndex = -1;
            dpDOB.SelectedDate = null;
            memberID = 0;
        }
    }
}