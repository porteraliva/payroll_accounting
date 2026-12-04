using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace yz1
{
    public partial class Table : Form
    {
        private SqlConnection sqlConnection = null;
        public Table()
        {
            InitializeComponent();
        }

        private void Table_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "dBtableDataSet2.TABLEEMPLOYEES". При необходимости она может быть перемещена или удалена.
            this.tABLEEMPLOYEESTableAdapter.Fill(this.dBtableDataSet2.TABLEEMPLOYEES);

            sqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBTable"].ConnectionString);

            sqlConnection.Open();

            SqlDataAdapter dataAdapter = new SqlDataAdapter("SELECT * FROM TABLEEMPLOYEES", sqlConnection);

            DataSet db = new DataSet();

            dataAdapter.Fill(db);

            dataGridView1.DataSource = db.Tables[0];
        }

        private async void ButtonInsert_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("INSERT INTO [TABLEEMPLOYEES] (FullName, JobTitle, Accurued, IncomeTax, ContributionToThePensionFund, ToPayoff, SalaryPerHour, HoursWorked) Values (@FullName, @JobTitle, @Accurued, @IncomeTax, @ContributionToThePensionFund, @ToPayoff, @SalaryPerHour, @HoursWorked)", sqlConnection);

            command.Parameters.AddWithValue("FullName", FIO.Text);
            command.Parameters.AddWithValue("JobTitle", JT.Text);
            command.Parameters.AddWithValue("Accurued", Nachisleno.Text);
            command.Parameters.AddWithValue("IncomeTax", PodNalog.Text);
            command.Parameters.AddWithValue("ContributionToThePensionFund", Pension.Text);
            command.Parameters.AddWithValue("ToPayoff", Zarplata.Text);
            command.Parameters.AddWithValue("SalaryPerHour", ZPHour.Text);
            command.Parameters.AddWithValue("HoursWorked", WorkHours.Text);
            
            await command.ExecuteNonQueryAsync();
        
        }

        private void Vvod_TextChanged(object sender, EventArgs e)
        {
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = $"FullName LIKE '%{Vvod.Text}%' or JobTitle LIKE '%{Vvod.Text}%'";
        }

        private void UpdateStrit_Click(object sender, EventArgs e)
        {

            
            this.tABLEEMPLOYEESTableAdapter.Fill(this.dBtableDataSet2.TABLEEMPLOYEES);
            sqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBTable"].ConnectionString);

            sqlConnection.Open();

            SqlDataAdapter dataAdapter = new SqlDataAdapter("SELECT * FROM TABLEEMPLOYEES", sqlConnection);

            DataSet db = new DataSet();

            dataAdapter.Fill(db);

            dataGridView1.DataSource = db.Tables[0];

            dataGridView2.DataSource = db.Tables[0];
        }

        private async void СhangeInfoButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text) && !string.IsNullOrWhiteSpace(textBox1.Text) &&
                !string.IsNullOrEmpty(textBox2.Text) && !string.IsNullOrWhiteSpace(textBox2.Text) &&
                !string.IsNullOrEmpty(textBox3.Text) && !string.IsNullOrWhiteSpace(textBox3.Text) &&
                !string.IsNullOrEmpty(textBox4.Text) && !string.IsNullOrWhiteSpace(textBox4.Text) &&
                !string.IsNullOrEmpty(textBox5.Text) && !string.IsNullOrWhiteSpace(textBox5.Text) &&
                !string.IsNullOrEmpty(textBox6.Text) && !string.IsNullOrWhiteSpace(textBox6.Text) &&
                !string.IsNullOrEmpty(textBox7.Text) && !string.IsNullOrWhiteSpace(textBox7.Text) &&
                !string.IsNullOrEmpty(textBox8.Text) && !string.IsNullOrWhiteSpace(textBox8.Text) &&
                !string.IsNullOrEmpty(textBox9.Text) && !string.IsNullOrWhiteSpace(textBox9.Text))

            {
                SqlCommand command = new SqlCommand("UPDATE [TABLEEMPLOYEES] SET [FullName]=@Fullname, [JobTitle]=@JobTitle, [Accurued]=@Accurued, [IncomeTax]=@IncomeTax, [ContributionToThePensionFund]=@ContributionToThePensionFund, [ToPayoff]=@ToPayoff, [SalaryPerHour]=@SalaryPerHour, [HoursWorked]=@HoursWorked WHERE [Id]=@Id", sqlConnection);

                command.Parameters.AddWithValue("Id", textBox9.Text);
                command.Parameters.AddWithValue("FullName", textBox8.Text);
                command.Parameters.AddWithValue("JobTitle", textBox5.Text);
                command.Parameters.AddWithValue("Accurued", textBox4.Text);
                command.Parameters.AddWithValue("IncomeTax", textBox3.Text);
                command.Parameters.AddWithValue("ContributionToThePensionFund", textBox2.Text);
                command.Parameters.AddWithValue("ToPayoff", textBox1.Text);
                command.Parameters.AddWithValue("SalaryPerHour", textBox6.Text);
                command.Parameters.AddWithValue("HoursWorked", textBox7.Text);

                await command.ExecuteNonQueryAsync();
            }

        }

        private async void button2_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("DELETE FROM [TABLEEMPLOYEES] WHERE Id=@Id", sqlConnection);

            command.Parameters.AddWithValue("Id",textBox10.Text);

            await command.ExecuteNonQueryAsync();
        }

        private void returnToMaiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            MenuForm menuForm = new MenuForm();
            menuForm.Show();
        }
    }
}
