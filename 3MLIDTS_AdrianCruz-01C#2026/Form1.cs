using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_AdrianCruz_01C_2026
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void btnAceptar_Click_1(object sender, EventArgs e)
        {
            string nombre = txNombre.Text;
            MessageBox.Show("Hola bienvenido:" + nombre, "Programacion avanzada 3M", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
