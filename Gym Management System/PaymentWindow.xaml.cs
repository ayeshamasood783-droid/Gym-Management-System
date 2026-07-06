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
    /// Interaction logic for PaymentWindow.xaml
    /// </summary>
    public partial class PaymentWindow : Window
    {
        public PaymentWindow()
        {
            InitializeComponent();
            LoadData(); // Added: Load data when window opens
        }

        SqlConnection con = new SqlConnection(
@"Data Source=desktop-jpjhjef;
        Initial Catalog=GymManagementDB;
        Integrated Security=True");

        int paymentID = 0;

        public void LoadData()
        {
            try
            {
                SqlDataAdapter adapter =
                new SqlDataAdapter(
                "SELECT * FROM Payments",
                con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dataGridPayments.ItemsSource =
                dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            con.Open();

            ComboBoxItem methodItem =
            (ComboBoxItem)cmbMethod.SelectedItem;

            ComboBoxItem statusItem =
            (ComboBoxItem)cmbStatus.SelectedItem;

            string method =
            methodItem.Content.ToString();

            string status =
            statusItem.Content.ToString();

            string query =
            "INSERT INTO Payments " +
            "(MemberID, Amount, PaymentDate, PaymentMethod, Status) " +
            "VALUES " +
            "(@MemberID, @Amount, @PaymentDate, @PaymentMethod, @Status)";

            SqlCommand cmd =
            new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@MemberID",
            txtMemberID.Text);

            cmd.Parameters.AddWithValue("@Amount",
            txtAmount.Text);

            cmd.Parameters.AddWithValue("@PaymentDate",
            dpPaymentDate.SelectedDate);

            cmd.Parameters.AddWithValue("@PaymentMethod",
            method);

            cmd.Parameters.AddWithValue("@Status",
            status);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Payment Added");

            LoadData(); // Refresh datagrid
        }

        private void dataGridPayments_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridPayments.SelectedItem != null)
            {
                DataRowView row =
               dataGridPayments.SelectedItem as DataRowView;

                if (row != null)
                {

                    paymentID =
                Convert.ToInt32(row["PaymentID"]);

                    txtPaymentID.Text =
                    row["PaymentID"].ToString();

                    txtMemberID.Text =
                    row["MemberID"].ToString();

                    txtAmount.Text =
                    row["Amount"].ToString();

                    dpPaymentDate.SelectedDate =
                    Convert.ToDateTime(row["PaymentDate"]);

                    cmbMethod.Text =
                    row["PaymentMethod"].ToString();

                    cmbStatus.Text =
                    row["Status"].ToString();
                }
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            con.Open();

            ComboBoxItem methodItem =
            (ComboBoxItem)cmbMethod.SelectedItem;

            ComboBoxItem statusItem =
            (ComboBoxItem)cmbStatus.SelectedItem;

            string method =
            methodItem.Content.ToString();

            string status =
            statusItem.Content.ToString();

            string query =
            "UPDATE Payments SET " +
            "MemberID=@MemberID, " +
            "Amount=@Amount, " +
            "PaymentDate=@PaymentDate, " +
            "PaymentMethod=@PaymentMethod, " +
            "Status=@Status " +
            "WHERE PaymentID=@PaymentID";

            SqlCommand cmd =
            new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@PaymentID",
            paymentID);

            cmd.Parameters.AddWithValue("@MemberID",
            txtMemberID.Text);

            cmd.Parameters.AddWithValue("@Amount",
            txtAmount.Text);

            cmd.Parameters.AddWithValue("@PaymentDate",
            dpPaymentDate.SelectedDate);

            cmd.Parameters.AddWithValue("@PaymentMethod",
            method);

            cmd.Parameters.AddWithValue("@Status",
            status);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Payment Updated");

            LoadData(); // Refresh datagrid
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            con.Open();

            string query =
            "DELETE FROM Payments " +
            "WHERE PaymentID=@PaymentID";

            SqlCommand cmd =
            new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@PaymentID",
            paymentID);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Payment Deleted");

            LoadData(); // Refresh datagrid
        }
    }
}