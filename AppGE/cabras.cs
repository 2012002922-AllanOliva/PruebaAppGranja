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
    public partial class cabras : Form
    {


        SqlConnection conn = new SqlConnection(@"Data Source=VELIZ\SQLEXPRESS; Initial Catalog=GEXPP111; Integrated Security=True");
        public cabras()
        {
            InitializeComponent();
            ObtenerRegistros();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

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
            try
            {
                if (textBox17.Text == "")

                    MessageBox.Show("Coloque la fecha");
                else
                {
                    conn.Open();
                    SqlDataAdapter sda = new SqlDataAdapter("INSERT INTO GranjaCabras (Fecha,Crias_Saanen_H, Crias_Saanen_M," +
                        "Crias_Alpino_H, Crias_Alpino_M,Crias_Cruza_H,Crias_Cruza_M, Crias_F1_H, Crias_F1_M, Total_Crias, Hato_Saanen," +
                        " Hato_Alpino, Hato_Cruza, Hato_Machos, Hato_Total,Total_General) VALUES ('" + textBox17.Text + "'," +
                        " '" + textBox1.Text + "','" + textBox2.Text + "', '" + textBox4.Text + "','" + textBox3.Text + "', " +
                        "'" + textBox6.Text + "','" + textBox5.Text + "'," + " '" + textBox8.Text + "'" + " '" + textBox7.Text + "'," +
                        " '" + textBox19.Text + "','" + textBox16.Text + "', '" + textBox14.Text + "', '" + textBox12.Text + "'," +
                        " '" + textBox10.Text + "', " + "'" + textBox21.Text + "'," +"'" + textBox23.Text + "')", conn);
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
            string sql = "SELECT * FROM GranjaCabras WHERE id=" + textBox17.Text;
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            SqlDataReader reader;
            conn.Open();

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    textBox17.Text = reader[0].ToString();
                    textBox1.Text = reader[1].ToString();
                    textBox2.Text = reader[2].ToString();
                    textBox4.Text = reader[3].ToString();
                    textBox3.Text = reader[3].ToString();
                    textBox6.Text = reader[0].ToString();
                    textBox5.Text = reader[1].ToString();
                    textBox8.Text = reader[2].ToString();
                    textBox7.Text = reader[3].ToString();
                    textBox19.Text = reader[3].ToString();
                    textBox16.Text = reader[0].ToString();
                    textBox14.Text = reader[2].ToString();
                    textBox12.Text = reader[3].ToString();
                    textBox10.Text = reader[1].ToString();
                    textBox21.Text = reader[3].ToString();
                    textBox23.Text = reader[3].ToString();
                   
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
            textBox17.Text = "";
        }

        private void groupBox15_Enter(object sender, EventArgs e)
        {

        }

        private void textBox21_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            LecheCabra le = new LecheCabra();
            le.ShowDialog();
        }
    }
}
