using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=vv.accdb");
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 Form2 = new Form2();

            Form2.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.клиентыTableAdapter.Fill(this.vvDataSet.Клиенты);
            this.клиентыTableAdapter.Fill(this.vvDataSet.Клиенты);
            LoadDataToDataGridView();

        }
        private void LoadDataToDataGridView()
        {
            string sql = "SELECT * FROM Клиенты";
            conn.Open();
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadDataToDataGridView();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fio = textBox1.Text;
            string sql = "SELECT * FROM Клиенты WHERE Фамилия LIKE @Family OR Имя LIKE @Name OR Отчество LIKE @Patronymic";
            conn.Open();
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Family", "%" + fio + "%");
            cmd.Parameters.AddWithValue("@Name", "%" + fio + "%");
            cmd.Parameters.AddWithValue("@Patronymic", "%" + fio + "%");
            OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
