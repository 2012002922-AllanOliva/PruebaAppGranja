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
    public partial class cabrasF : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=VELIZ\SQLEXPRESS; Initial Catalog=GEXPP111; Integrated Security=True");


        public cabrasF()
        {
            InitializeComponent();
            ObtenerRegistros();
        }
        private void ObtenerRegistros()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from GranjaCabras", conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "nombre");
            dataGridView1.DataSource = ds.Tables["nombre"].DefaultView;
        }

        private void button1_Click(object sender, EventArgs e)
        {

                // Si los textBox están vacíos, tomamos 0
            int a = string.IsNullOrEmpty(textBox2.Text) ? 0 : Convert.ToInt32(textBox2.Text);
            int b = string.IsNullOrEmpty(textBox3.Text) ? 0 : Convert.ToInt32(textBox3.Text);
            int c = string.IsNullOrEmpty(textBox4.Text) ? 0 : Convert.ToInt32(textBox4.Text);
            int d = string.IsNullOrEmpty(textBox5.Text) ? 0 : Convert.ToInt32(textBox5.Text);
            int i = string.IsNullOrEmpty(textBox6.Text) ? 0 : Convert.ToInt32(textBox6.Text);
            int f = string.IsNullOrEmpty(textBox7.Text) ? 0 : Convert.ToInt32(textBox7.Text);
            int g = string.IsNullOrEmpty(textBox8.Text) ? 0 : Convert.ToInt32(textBox8.Text);
            int h = string.IsNullOrEmpty(textBox2.Text) ? 0 : Convert.ToInt32(textBox9.Text);
            int resultado = (a + b +c +d +i + f + g +h);
                textBox10.Text = resultado.ToString();


            int j = string.IsNullOrEmpty(textBox11.Text) ? 0 : Convert.ToInt32(textBox11.Text);
            int k = string.IsNullOrEmpty(textBox12.Text) ? 0 : Convert.ToInt32(textBox12.Text);
            int m = string.IsNullOrEmpty(textBox13.Text) ? 0 : Convert.ToInt32(textBox13.Text);
            int n = string.IsNullOrEmpty(textBox14.Text) ? 0 : Convert.ToInt32(textBox14.Text);
            int resultadoo = (j + k + m + n);
            textBox15.Text = resultadoo.ToString();


            int resultadooo = (a + b + c + d + i + f + g + h+ j + k + m + n);
            textBox16.Text = resultadooo.ToString();

            try
            {
                if (textBox1.Text == "")

                    MessageBox.Show("Coloque la fecha");
                else
                {
                    conn.Open();
                    SqlDataAdapter sda = new SqlDataAdapter("INSERT INTO GranjaCabras (Fecha,Crias_Saanen_H, Crias_Saanen_M," +
                        "Crias_Alpino_H, Crias_Alpino_M,Crias_Cruza_H,Crias_Cruza_M, Crias_F1_H, Crias_F1_M, Total_Crias, Hato_Saanen," +
                        " Hato_Alpino, Hato_Cruza, Hato_Machos, Hato_Total,Total_General) VALUES ('" + textBox1.Text + "'," +
                        " '" + textBox2.Text + "','" + textBox3.Text + "', '" + textBox4.Text + "','" + textBox5.Text + "', " +
                        "'" + textBox6.Text + "','" + textBox7.Text + "'," + " '" + textBox8.Text + "'," +" '" + textBox9.Text + "'," +
                        " '" + textBox10.Text + "','" + textBox11.Text + "', '" + textBox12.Text + "', '" + textBox13.Text + "'," +
                        " '" + textBox14.Text + "', " + "'" + textBox15.Text + "'," + "'" + textBox16.Text + "')", conn);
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

        private void button2_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM GranjaCabras WHERE DATE=" + textBox1.Text;
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            SqlDataReader reader;
            conn.Open();

            try
            {
                reader=cmd.ExecuteReader();
                if (reader.Read())
                {
                    textBox1.Text = reader[0].ToString();
                    textBox2.Text = reader[1].ToString();
                    textBox3.Text = reader[2].ToString();
                    textBox4.Text = reader[3].ToString();
                    textBox5.Text = reader[4].ToString();
                    textBox6.Text = reader[5].ToString();
                    textBox7.Text = reader[6].ToString();
                    textBox8.Text = reader[7].ToString();
                    textBox9.Text = reader[8].ToString();
                    textBox10.Text = reader[9].ToString();
                    textBox11.Text = reader[10].ToString();
                    textBox12.Text = reader[11].ToString();
                    textBox13.Text = reader[12].ToString();
                    textBox14.Text = reader[13].ToString();
                    textBox15.Text = reader[14].ToString();
                    textBox16.Text = reader[15].ToString();


                }
                else
                {
                    MessageBox.Show("Ningun registro encontrado con la fecha");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error: " + ex.ToString());
            }
            finally
            {
                conn.Close();
            }
            textBox1.Text = "";
        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            LecheCabra le = new LecheCabra();
            le.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string sql = "DELETE FROM GranjaCabras WHERE Fecha=" + textBox1.Text;
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            conn.Open();

            try
            {
                int i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    MessageBox.Show("Registro eliminado correctamente");
                    ObtenerRegistros();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error: " + ex.ToString());
            }
            finally
            { conn.Close(); }
        }
    }
}
