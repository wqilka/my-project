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

namespace WindowsFormsApplication1
{
    public partial class Form2 : Form
    {
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=vv.accdb");

        public Form2()
        {
            InitializeComponent();
            InitializeComboBox();
        }

        private void InitializeComboBox()
        {
            comboBox1.Items.Add("Бронзовая");
            comboBox1.Items.Add("Серебряная");
            comboBox1.Items.Add("Золотая");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Fam = textBox1.Text;
            string im = textBox2.Text;
            string ot = textBox3.Text;
            string nf = textBox4.Text;
            string Programm = comboBox1.SelectedItem.ToString();

            string ins = "INSERT INTO Клиенты VALUES ('" + Fam + "', '" + im + "', '" + ot + "', '" + nf + "', '" + Programm + "')";

            conn.Open();

            OleDbCommand dbCommand = new OleDbCommand(ins, conn);

            try
            {
                if (dbCommand.ExecuteNonQuery() != 1)
                {
                    MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
                }
                else
                {
                    MessageBox.Show("Данные добавлены", "Внимание!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении данных: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
