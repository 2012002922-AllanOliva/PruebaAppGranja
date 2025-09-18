using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGE
{
    public partial class Form1 : Form
    {


        SqlConnection conn = new SqlConnection(@"Data Source=VELIZ\SQLEXPRESS; Initial Catalog=GEXPP111; Integrated Security=True");
        public Form1()
        {
            InitializeComponent();
            textBox1.Focus();

        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (textBox1.Text == "hola" || textBox2.Text=="1234") {
                principal ne = new principal();
                ne.ShowDialog();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Contraseña Incorrecta");
                textBox1.Clear();
                textBox2.Clear();
               
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection conexion = new SqlConnection(@"Data Source=VELIZ\SQLEXPRESS; Initial Catalog=GEXPP111; Integrated Security=True");
            conexion.Open();
            MessageBox.Show("Conexion Exitosa!!!");
            conexion.Close();
            MessageBox.Show("Se cerro la conexión");
        }
    }
}
