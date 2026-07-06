using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Gym_Management_System
{
    public partial class AddInjury : Window
    {
        int trainerID;

        SqlConnection con = new SqlConnection(
        @"Data Source=desktop-jpjhjef; Initial Catalog=GymManagementDB; Integrated Security=True");

        public AddInjury(int tid)
        {
            InitializeComponent();
            trainerID = tid;
            LoadMembers();
        }

        // ✅ LOAD ONLY TRAINER MEMBERS
        void LoadMembers()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT MemberID, FirstName FROM Members WHERE TrainerID=@id", con);

            da.SelectCommand.Parameters.AddWithValue("@id", trainerID);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbMember.ItemsSource = dt.DefaultView;
        }

        // ✅ SAVE INJURY
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbMember.SelectedValue == null ||
                    cmbType.SelectedItem == null ||
                    cmbStatus.SelectedItem == null)
                {
                    MessageBox.Show("Fill all fields ❗");
                    return;
                }

                string type = ((ComboBoxItem)cmbType.SelectedItem).Content.ToString();
                string status = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                 "INSERT INTO Injuries (MemberID, InjuryType, Description, InjuryDate, RecoveryStatus) VALUES (@m,@t,@d,GETDATE(),@s)", con);

                cmd.Parameters.AddWithValue("@m", cmbMember.SelectedValue);
                cmd.Parameters.AddWithValue("@t", type);
                cmd.Parameters.AddWithValue("@d", txtDesc.Text);
                cmd.Parameters.AddWithValue("@s", status);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Injury Added Successfully ✅");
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