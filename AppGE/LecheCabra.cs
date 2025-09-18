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
    public partial class LecheCabra : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=VELIZ\SQLEXPRESS; Initial Catalog=GEXPP111; Integrated Security=True");
        public LecheCabra()
        {
            InitializeComponent();
            ObtenerRegistros();
        }
        private void ObtenerRegistros()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from LecheCabra", conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "nombre");
            dataGridView1.DataSource = ds.Tables["nombre"].DefaultView;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            double a = string.IsNullOrEmpty(textBox1.Text) ? 0 : Convert.ToDouble(textBox1.Text);
            double b = string.IsNullOrEmpty(textBox2.Text) ? 0 : Convert.ToDouble(textBox2.Text);
            double c = string.IsNullOrEmpty(textBox3.Text) ? 0 : Convert.ToDouble(textBox3.Text);
            double d = string.IsNullOrEmpty(textBox4.Text) ? 0 : Convert.ToDouble(textBox4.Text);
            double i = string.IsNullOrEmpty(textBox5.Text) ? 0 : Convert.ToDouble(textBox5.Text);
            double f = string.IsNullOrEmpty(textBox6.Text) ? 0 : Convert.ToDouble(textBox6.Text);
            double resultado = (a + b) - c - d - i - f ;
            textBox8.Text = resultado.ToString();

            try
            {
                if (textBox7.Text == "")

                    MessageBox.Show("Coloque la fecha");
                else
                {
                    conn.Open();
                    SqlDataAdapter sda = new SqlDataAdapter("INSERT INTO LecheCabra (Fecha,Leche_Acumulada, LEche_delDia," +
                        "LEche_Venta, Leche_produccion,Leche_alimentacion, Leche_descomposicion, Leche_total) VALUES ('" + textBox7.Text + "'," +
                        " '" + textBox1.Text + "','" + textBox2.Text + "', '" + textBox3.Text + "','" + textBox4.Text + "', " +
                        "'" + textBox5.Text + "','" + textBox6.Text + "'," + " '" + textBox8.Text +  "')", conn);
                    sda.SelectCommand.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Datos Almacenados Correctamente");
                    ObtenerRegistros();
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
