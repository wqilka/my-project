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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApplication1
{
    public partial class Form5 : Form
    {
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=vv.accdb");
        public Form5()
        {
            InitializeComponent();
            InitializeComboBox();
        }
        private void InitializeComboBox()
        {
            comboBox1.Items.Add("Готов");
            comboBox1.Items.Add("Не готов");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Nom = textBox4.Text;
            string Nai = textBox1.Text;
            string zac = textBox2.Text;
            decimal St = decimal.Parse(textBox3.Text);
            string stat = comboBox1.SelectedItem.ToString();
            DateTime Datas = monthCalendar1.SelectionStart;

            string ins = "INSERT INTO Заказы VALUES ('" + Nom + "','" + Nai + "', '" + zac + "', '" + St + "', '" + stat + "', '" + Datas + "')";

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
