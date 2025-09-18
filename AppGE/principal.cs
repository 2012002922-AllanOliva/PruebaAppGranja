using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGE
{
    public partial class principal : Form
    {
        public principal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cerdos n = new cerdos();
            n.ShowDialog();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cabrasF jo = new cabrasF();
            jo.ShowDialog();
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            vacas jp = new vacas();
            jp.ShowDialog();
            
        }
    }
}
