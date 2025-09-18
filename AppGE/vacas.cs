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
    public partial class vacas : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=VELIZ\SQLEXPRESS; Initial Catalog=GEXPP111; Integrated Security=True");
        
        public vacas()
        {
            InitializeComponent();
            ObtenerRegistros();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            registrovaca va = new registrovaca();
            va.ShowDialog();
        }
        private void ObtenerRegistros()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from GranjaL", conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "nombre");
            dataGridView1.DataSource = ds.Tables["nombre"].DefaultView;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "" || textBox22.Text == "" || textBox4.Text == "")

                    MessageBox.Show("Llene los campos necesarios");
                else
                {
                    conn.Open();
                    SqlDataAdapter sda = new SqlDataAdapter("insert into GranjaL(Fecha, matutina, vespertina) values('" + textBox1.Text + "', '" + textBox22.Text + "', '" + textBox4.Text + "')", conn);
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
