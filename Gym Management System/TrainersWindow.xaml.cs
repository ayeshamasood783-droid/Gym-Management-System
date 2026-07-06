using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Gym_Management_System
{
    public partial class TrainersWindow : Window
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=desktop-jpjhjef; Initial Catalog=GymManagementDB; Integrated Security=True");

        int trainerID = 0;
        int userID = 0;

        public TrainersWindow()
        {
            InitializeComponent();
            LoadData();
        }

        // ✅ LOAD DATA
        public void LoadData()
        {
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT TrainerID, UserID, FirstName, LastName, Gender, Specialization, Phone, Email, Salary FROM Trainers",
                    con);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridTrainers.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ✅ ADD TRAINER
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                con.Open();

                string gender = (cmbGender.SelectedItem as ComboBoxItem)?.Content.ToString();

                SqlCommand cmd = new SqlCommand("AddTrainerWithUser", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Password", "123");
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@Gender", gender ?? "");
                cmd.Parameters.AddWithValue("@Specialization", txtSpecialization.Text);
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Salary", txtSalary.Text);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Trainer Added Successfully ✅");
                LoadData();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }
        // ✅ SELECT ROW FIX
        private void dataGridTrainers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dataGridTrainers.SelectedItem == null) return;

                DataRowView row = dataGridTrainers.SelectedItem as DataRowView;

                if (row == null) return;

                trainerID = Convert.ToInt32(row["TrainerID"]);
                userID = Convert.ToInt32(row["UserID"]);

                txtTrainerID.Text = row["TrainerID"].ToString();
                txtUserID.Text = row["UserID"].ToString();
                txtFirstName.Text = row["FirstName"].ToString();
                txtLastName.Text = row["LastName"].ToString();
                txtPhone.Text = row["Phone"].ToString();
                txtEmail.Text = row["Email"].ToString();
                txtSpecialization.Text = row["Specialization"].ToString();
                txtSalary.Text = row["Salary"].ToString();

                cmbGender.Text = row["Gender"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ✅ UPDATE
        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (trainerID == 0)
            {
                MessageBox.Show("Select trainer first");
                return;
            }

            try
            {
                con.Open();

                string gender = "";
                if (cmbGender.SelectedItem != null)
                {
                    gender = ((ComboBoxItem)cmbGender.SelectedItem).Content.ToString();
                }

                // UPDATE TRAINER
                string query = @"UPDATE Trainers SET
                                FirstName=@FirstName,
                                LastName=@LastName,
                                Gender=@Gender,
                                Specialization=@Specialization,
                                Phone=@Phone,
                                Email=@Email,
                                Salary=@Salary
                                WHERE TrainerID=@TrainerID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@TrainerID", trainerID);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Specialization", txtSpecialization.Text);
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Salary", txtSalary.Text);

                cmd.ExecuteNonQuery();

                // UPDATE USER
                SqlCommand cmd2 = new SqlCommand(
                    "UPDATE Users SET Username=@u WHERE UserID=@id", con);

                cmd2.Parameters.AddWithValue("@u", txtEmail.Text);
                cmd2.Parameters.AddWithValue("@id", userID);

                cmd2.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Trainer Updated ✅");

                LoadData();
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
            if (trainerID == 0)
            {
                MessageBox.Show("Select trainer first");
                return;
            }

            try
            {
                con.Open();

                // DELETE TRAINER
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Trainers WHERE TrainerID=@id", con);
                cmd.Parameters.AddWithValue("@id", trainerID);
                cmd.ExecuteNonQuery();

                // DELETE USER
                SqlCommand cmd2 = new SqlCommand(
                    "DELETE FROM Users WHERE UserID=@uid", con);
                cmd2.Parameters.AddWithValue("@uid", userID);
                cmd2.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Trainer Deleted ✅");

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // ✅ CLEAR FORM
        void ClearFields()
        {
            txtTrainerID.Text = "";
            txtUserID.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtSpecialization.Text = "";
            txtSalary.Text = "";
            cmbGender.SelectedIndex = -1;

            trainerID = 0;
            userID = 0;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            txtTrainerID.Clear();
            txtUserID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            cmbGender.SelectedIndex = -1;
            txtSpecialization.SelectedIndex = -1;
            txtPhone.Clear();
            txtEmail.Clear();
            txtSalary.Clear();
        }
    }
}