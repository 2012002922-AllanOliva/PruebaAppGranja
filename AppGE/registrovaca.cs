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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AppGE
{
    public partial class registrovaca : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=VELIZ\SQLEXPRESS; Initial Catalog=GEXPP111; Integrated Security=True");
        public registrovaca()
        {
            InitializeComponent();
            ObtenerRegistrosH();
            ObtenerRegistrosM();
        }
        private void ObtenerRegistrosH()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from GranjaVacasH", conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "nombre");
            dataGridView1.DataSource = ds.Tables["nombre"].DefaultView;
        }
        private void ObtenerRegistrosM()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from GranjaVacasM", conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "nombre");
            dataGridView2.DataSource = ds.Tables["nombre"].DefaultView;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "" )

                    MessageBox.Show("Llene los campos necesarios");
                else
                {
                    conn.Open();
                    SqlDataAdapter sda = new SqlDataAdapter("insert into GranjaVacasH(arete, nombre, nacimiento, venta, muerte, parto, raza, madre, padre) values('" + textBox1.Text + "', '" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','" + textBox7.Text + "', '" + textBox8.Text + "','" + textBox9.Text + "')", conn);
                    SqlDataAdapter sdaa = new SqlDataAdapter("insert into GranjaVacasM(arete, nombre, nacimiento, venta, muerte, donacion, traslado, raza, madre, padre, hijo) values('" + textBox18.Text + "', '" + textBox17.Text + "','" + textBox16.Text + "','" + textBox15.Text + "','" + textBox14.Text + "','" + textBox20.Text + "','" + textBox13.Text + "', '" + textBox12.Text + "','" + textBox11.Text + "','" + textBox10.Text + "','" + textBox19.Text + "')", conn);
                    sda.SelectCommand.ExecuteNonQuery();
                    sdaa.SelectCommand.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Datos Almacenados Correctamente");
                    ObtenerRegistrosH();
                    ObtenerRegistrosM();
                }

            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error de sql Verificar " + ex.ToString());

            }
        }
    }
}
