using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgenciaViajes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void destinosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDestino destino = new FormDestino();
            destino.ShowDialog();
        }

        private void ofertasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormOfertas ofertas = new FormOfertas();
            ofertas.ShowDialog();
        }

        private void reservasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormReserva reserva = new FormReserva();
            reserva.ShowDialog();
        }
    }
}
