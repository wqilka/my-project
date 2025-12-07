using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Data.OleDb;

namespace WindowsFormsApplication1
{
    public partial class Form3 : Form
    {
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=vv.accdb");
        public Form3()
        {
            InitializeComponent();
            InitializeComboBox();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            this.заказыTableAdapter.Fill(this.vvDataSet.Заказы);
            LoadDataToDataGridView();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedStatus = comboBox1.SelectedItem.ToString();

            UpdateOrdersTable(selectedStatus);
        }
        private void UpdateOrdersTable(string status)
        {
            string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=vv.accdb;";
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Заказы WHERE Статус = @Status";
                OleDbCommand command = new OleDbCommand(query, connection);
                command.Parameters.AddWithValue("@Status", status);

                OleDbDataAdapter adapter = new OleDbDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;
            }
        }
        private void InitializeComboBox()
        {
            comboBox1.Items.Add("Готов");
            comboBox1.Items.Add("Не готов");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form5 Form5 = new Form5();
            Form5.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadDataToDataGridView();
        }
        private void LoadDataToDataGridView()
        {
            string sql = "SELECT * FROM Заказы";
            conn.Open();
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();  
            Form1.Show();
        }
    }
}
